using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;

namespace FiveDpi.DiscordOnly;

internal sealed class EngineController : IDisposable
{
    private readonly string discordFolder;
    private readonly string engineFolder;
    private ChildProcessGroup? children;
    private Process? dpi;
    private Process? router;
    private DiscordRelay? relay;
    private Semaphore? ownership;
    private bool ownsOwnership;

    internal EngineController()
    {
        discordFolder = Path.GetFullPath(Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Discord"))
            .TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
        engineFolder = Path.Combine(AppContext.BaseDirectory, "engines");
    }

    internal async Task StartAsync(Action<string> progress, CancellationToken token, bool globalMode = false)
    {
        EnsurePacketFilterDriver();

        if (!globalMode && !File.Exists(Path.Combine(discordFolder, "Update.exe")))
            throw new IOException($"Discord bulunamadı: {discordFolder}");

        foreach (var name in new[] { "ProxiFyre", "ciadpi", "goodbyedpi", "winws", "winws2" })
        {
            using var probe = Process.GetProcessesByName(name).FirstOrDefault();
            if (probe != null) throw new InvalidOperationException(
                $"Başka bir DPI/proxy motoru çalışıyor: {name}. Önce onu kapat.");
        }

        var dpiPath = Path.Combine(engineFolder, "byedpi", "ciadpi.exe");
        var routerPath = Path.Combine(engineFolder, "proxifyre", "ProxiFyre.exe");
        if (!File.Exists(dpiPath) || !File.Exists(routerPath))
            throw new IOException("Motor dosyaları eksik. discord-only\engines klasörünü koru.");

        try
        {
            ownership = new Semaphore(1, 1, "Global\\FiveDpi.DiscordOnly");
            ownsOwnership = ownership.WaitOne(0);
            if (!ownsOwnership) throw new IOException("Başka bir FiveDPI oturumu zaten çalışıyor.");

            children = new ChildProcessGroup();
            string[][] profiles =
            [
                ["--split", "1", "--disorder", "3+s", "--tlsrec", "1+s", "--udp-fake", "6"],
                ["--split", "1+s", "--disorder", "3+s", "--udp-fake", "6"],
                ["--split", "1", "--tlsrec", "1+s", "--udp-fake", "6"]
            ];

            Exception? lastFailure = null;
            for (var i = 0; i < profiles.Length; i++)
            {
                token.ThrowIfCancellationRequested();
                progress($"Discord stratejisi deneniyor ({i + 1}/{profiles.Length})…");
                var port = FreePort();
                dpi = children.Start(dpiPath, new[] { "--ip", "127.0.0.1", "--port", port.ToString() }
                    .Concat(profiles[i]));
                try
                {
                    await WaitForPortAsync(dpi, port, token);
                    relay = new DiscordRelay(port);
                    await ProbeAsync(relay.Port, globalMode, token);
                    lastFailure = null;
                    break;
                }
                catch (Exception ex) when (ex is HttpRequestException or IOException or SocketException or OperationCanceledException)
                {
                    token.ThrowIfCancellationRequested();
                    lastFailure = ex;
                    relay?.Dispose();
                    relay = null;
                    Kill(dpi);
                    dpi = null;
                }
            }

            if (lastFailure != null || relay == null)
                throw new IOException("Bu bağlantıda hiçbir Discord stratejisi doğrulanamadı. " + lastFailure?.Message, lastFailure);

            progress(globalMode
                ? "Tüm internet TCP trafiği için paket yönlendirmesi başlatılıyor…"
                : "Sadece Discord klasörü için paket yönlendirmesi başlatılıyor…");
            await File.WriteAllTextAsync(Path.Combine(Path.GetDirectoryName(routerPath)!, "app-config.json"),
                RouterConfiguration(discordFolder, relay.Port, globalMode), token);

            var ready = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            router = children.Start(routerPath, [], line =>
            {
                progress("ProxiFyre: " + line);
                if (line.Contains("ProxiFyre Service is running", StringComparison.Ordinal)) ready.TrySetResult();
                if (line.Contains("Failed to", StringComparison.OrdinalIgnoreCase))
                    ready.TrySetException(new IOException(line));
            });
            router.Exited += (_, _) => ready.TrySetException(
                new IOException("ProxiFyre kapandı. Windows Packet Filter sürücüsü kurulu mu?"));
            await ready.Task.WaitAsync(TimeSpan.FromSeconds(12), token);
            if (router.HasExited) throw new IOException("ProxiFyre başlatılamadı.");
            progress(globalMode
                ? "Hazır. Tüm internet TCP trafiği yönlendiriliyor; yerel ağ doğrudan."
                : "Hazır. Tarayıcılar ve diğer uygulamalar doğrudan kalıyor.");
        }
        catch
        {
            Dispose();
            throw;
        }
    }

    internal async Task RestartAsync(Action<string> progress, CancellationToken token, bool globalMode)
    {
        Dispose();
        await Task.Delay(150, token);
        await StartAsync(progress, token, globalMode);
    }

    private static void EnsurePacketFilterDriver()
    {
        var driverPath = Path.Combine(Environment.SystemDirectory, "drivers", "ndisrd.sys");
        var sc = new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, "sc.exe"),
            "query NDISRD")
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };
        using var check = Process.Start(sc);
        if (check == null) throw new IOException("Windows servis denetimi başlatılamadı.");
        check.WaitForExit(3000);
        var output = check.StandardOutput.ReadToEnd() + check.StandardError.ReadToEnd();
        if (check.ExitCode != 0 || !File.Exists(driverPath))
            throw new IOException(
                "Windows Packet Filter (NDISRD) sürücüsü kurulu değil. " +
                "Başka bir DPI uygulamasının sürücüsü bunun yerine geçmez. " +
                "Resmi x64 ProxiFyre kurulumunu çalıştırıp Windows’u yeniden başlat, sonra FiveDPI’ı tekrar aç. " +
                "İndirme: https://github.com/wiresock/proxifyre/releases/tag/v2.6.4\n\n" +
                $"sc.exe çıktısı: {output.Trim()}");
    }

    internal static async Task ProbeAsync(int proxyPort, bool globalMode, CancellationToken token)
    {
        using var client = new HttpClient(new SocketsHttpHandler
        {
            Proxy = new WebProxy($"socks5://127.0.0.1:{proxyPort}"),
            UseProxy = true,
            AllowAutoRedirect = false,
            ConnectTimeout = TimeSpan.FromSeconds(8)
        }) { Timeout = TimeSpan.FromSeconds(10) };
        var endpoint = globalMode ? "https://example.com/" : "https://discord.com/api/v10/gateway";
        using var response = await client.GetAsync(endpoint, token);
        response.EnsureSuccessStatusCode();
        if (globalMode) return;
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync(token));
        if (!json.RootElement.TryGetProperty("url", out var gateway) ||
            gateway.GetString() != "wss://gateway.discord.gg")
            throw new IOException("Discord gateway beklenmeyen cevap verdi.");
    }

    private static string RouterConfiguration(string folder, int port, bool globalMode) => JsonSerializer.Serialize(new
    {
        logLevel = "Info",
        bypassLan = globalMode,
        proxies = new[] { new
        {
            appNames = new[] { globalMode ? "" : folder },
            socks5ProxyEndpoint = $"127.0.0.1:{port}",
            supportedProtocols = globalMode ? new[] { "TCP" } : new[] { "TCP", "UDP" },
            supportedAddressFamilies = new[] { "IPv4", "IPv6" }
        } },
        excludes = globalMode
            ? new[] { "FiveDpi.DiscordOnly.exe", "ProxiFyre.exe", "ciadpi.exe" }
            : Array.Empty<string>()
    }, new JsonSerializerOptions { WriteIndented = true });

    private static int FreePort()
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        var port = ((IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();
        return port;
    }

    private static async Task WaitForPortAsync(Process process, int port, CancellationToken token)
    {
        for (var i = 0; i < 60; i++)
        {
            if (process.HasExited) throw new IOException("ByeDPI başlatılamadı.");
            using var client = new TcpClient();
            try { await client.ConnectAsync(IPAddress.Loopback, port, token); return; }
            catch (SocketException) { await Task.Delay(100, token); }
        }
        throw new IOException("ByeDPI yerel portu açmadı.");
    }

    private static void Kill(Process? process)
    {
        if (process == null) return;
        try { if (!process.HasExited) process.Kill(entireProcessTree: true); } catch { }
        try { process.WaitForExit(3000); } catch { }
        process.Dispose();
    }

    public void Dispose()
    {
        relay?.Dispose();
        relay = null;
        children?.Dispose();
        children = null;
        dpi = null;
        router = null;
        if (ownsOwnership) { try { ownership?.Release(); } catch { } }
        ownsOwnership = false;
        ownership?.Dispose();
        ownership = null;
    }
}
