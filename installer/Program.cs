using System.Diagnostics;
using System.IO.Compression;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Microsoft.Win32;
using System.Windows.Forms;

namespace FiveDpi.Setup;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        if (args.Any(arg => string.Equals(arg, "/uninstall", StringComparison.OrdinalIgnoreCase)))
        {
            Application.Run(new UninstallForm(args.Any(arg => string.Equals(arg, "/confirmed", StringComparison.OrdinalIgnoreCase))));
            return;
        }

        Application.Run(new SetupForm());
    }
}

internal sealed class UninstallForm : Form
{
    private readonly Label status = new();
    private readonly ProgressBar progress = new();
    private readonly bool confirmed;

    internal UninstallForm(bool confirmed)
    {
        this.confirmed = confirmed;
        Text = "FiveDPI kaldırılıyor";
        Icon = Icon.ExtractAssociatedIcon(Environment.ProcessPath ?? "");
        ClientSize = new Size(470, 170);
        MinimumSize = Size;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ControlBox = false;
        StartPosition = FormStartPosition.CenterScreen;

        var title = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            Location = new Point(26, 22),
            Text = "FiveDPI kaldırılıyor"
        };
        status.AutoSize = false;
        status.Size = new Size(418, 42);
        status.Location = new Point(28, 62);
        status.Text = "Kaldırma işlemi hazırlanıyor…";
        progress.Location = new Point(28, 120);
        progress.Size = new Size(418, 18);
        progress.Style = ProgressBarStyle.Marquee;

        Controls.AddRange([title, status, progress]);
        Shown += async (_, _) => await RunAsync();
    }

    private async Task RunAsync()
    {
        if (!confirmed)
        {
            var answer = MessageBox.Show(
                "FiveDPI ve ayarları bilgisayarından kaldırılacak. Devam etmek istiyor musun?",
                "FiveDPI'ı kaldır",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);
            if (answer != DialogResult.Yes)
            {
                Close();
                return;
            }
        }

        try
        {
            await Task.Run(() => Installer.Uninstall(message =>
            {
                if (!IsDisposed && IsHandleCreated)
                    BeginInvoke(() => status.Text = message);
            }));
            status.Text = "FiveDPI kaldırıldı. Pencere kapatılıyor…";
            await Task.Delay(700);
            Close();
        }
        catch (Exception ex)
        {
            progress.Style = ProgressBarStyle.Continuous;
            progress.Value = 0;
            ControlBox = true;
            status.Text = "Kaldırma tamamlanamadı.";
            MessageBox.Show(this, ex.Message, "FiveDPI kaldırılamadı", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

internal sealed class SetupForm : Form
{
    private readonly Label status = new();
    private readonly ProgressBar progress = new();
    private readonly CheckBox autoStart = new();
    private readonly CheckBox desktopShortcut = new();
    private readonly Button install = new();

    internal SetupForm()
    {
        Text = "FiveDPI kurulumu";
        Icon = Icon.ExtractAssociatedIcon(Environment.ProcessPath ?? "");
        ClientSize = new Size(560, 365);
        MinimumSize = Size;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;

        var title = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 18, FontStyle.Bold),
            Location = new Point(28, 24),
            Text = "FiveDPI"
        };
        var subtitle = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 10),
            Location = new Point(30, 62),
            Text = "Discord için sade, uygulama bazlı bağlantı yardımcısı"
        };
        var detail = new Label
        {
            AutoSize = false,
            Size = new Size(500, 65),
            Location = new Point(30, 100),
            Text = "FiveDPI yalnızca Discord klasörünü yönlendirir. Tarayıcılar, oyunlar ve diğer uygulamalar doğrudan bağlantıda kalır. Windows Packet Filter bileşeni kurulum sırasında resmi ProxiFyre paketinden doğrulanarak yüklenir."
        };
        autoStart.AutoSize = true;
        autoStart.Checked = true;
        autoStart.Location = new Point(30, 183);
        autoStart.Text = "Windows açıldığında FiveDPI otomatik başlasın";

        desktopShortcut.AutoSize = true;
        desktopShortcut.Checked = true;
        desktopShortcut.Location = new Point(30, 208);
        desktopShortcut.Text = "Masaüstüne FiveDPI kısayolu oluştur";

        progress.Location = new Point(30, 250);
        progress.Size = new Size(500, 18);
        progress.Style = ProgressBarStyle.Marquee;
        progress.Visible = false;

        status.AutoSize = false;
        status.Size = new Size(500, 25);
        status.Location = new Point(30, 275);
        status.Text = "Kuruluma hazır.";

        install.Text = "Kur ve başlat";
        install.Size = new Size(135, 34);
        install.Location = new Point(395, 315);
        install.Click += async (_, _) => await InstallAsync();

        Controls.AddRange([title, subtitle, detail, autoStart, desktopShortcut, progress, status, install]);
        AcceptButton = install;
    }

    private async Task InstallAsync()
    {
        install.Enabled = false;
        autoStart.Enabled = false;
        desktopShortcut.Enabled = false;
        progress.Visible = true;
        try
        {
            await Installer.InstallAsync(autoStart.Checked, desktopShortcut.Checked, SetStatus);
            status.Text = "Kurulum tamamlandı.";
            MessageBox.Show(this,
                "FiveDPI kurulumu tamamlandı.\n\n" +
                "Uygulamayı daha sonra masaüstündeki veya Başlat menüsündeki FiveDPI simgesinden açabilirsin.",
                "FiveDPI hazır", MessageBoxButtons.OK, MessageBoxIcon.Information);
            status.Text = "FiveDPI başlatılıyor…";
            await Task.Delay(500);
            Installer.LaunchInstalledApp();
            Close();
        }
        catch (Exception ex)
        {
            progress.Visible = false;
            install.Enabled = true;
            autoStart.Enabled = true;
            desktopShortcut.Enabled = true;
            status.Text = "Kurulum başarısız.";
            MessageBox.Show(this, ex.Message, "FiveDPI kurulumu", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void SetStatus(string message)
    {
        if (IsDisposed) return;
        status.Text = message;
        status.Refresh();
    }
}

internal static class Installer
{
    private const string Version = "0.4.1";
    private const string DependencyUrl = "https://github.com/wiresock/proxifyre/releases/download/v2.6.4/ProxiFyre-2.6.4-win-x64-setup.exe";
    private const string DependencySha256 = "AFAF3AC8A2069F9653ADB1B4A63B31D1EDD8AA109CCDC367CF0D4462E78F5027";
    private const string TaskName = "FiveDPI Discord-only";
    private static readonly string InstallDirectory = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "FiveDPI");
    private static readonly string AppPath = Path.Combine(InstallDirectory, "FiveDpi.DiscordOnly.exe");
    private static readonly string SetupPath = Path.Combine(InstallDirectory, "FiveDPI-Setup.exe");
    private static readonly string DesktopShortcutPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "FiveDPI.lnk");
    private static readonly string StartMenuShortcutPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.Programs), "FiveDPI", "FiveDPI.lnk");

    internal static async Task InstallAsync(bool autoStart, bool createDesktopShortcut, Action<string> progress)
    {
        EnsureNotRunning();
        Directory.CreateDirectory(InstallDirectory);
        progress("FiveDPI dosyaları hazırlanıyor…");

        await using (var payload = typeof(Installer).Assembly.GetManifestResourceStream("FiveDpi.Setup.Payload.zip")
            ?? throw new IOException("Kurulum paketi bozuk: uygulama payload'ı bulunamadı."))
        {
            ZipFile.ExtractToDirectory(payload, InstallDirectory, overwriteFiles: true);
        }
        EnsurePayloadFiles();

        var driverNeedsRestart = false;
        if (!PacketFilterInstalled())
        {
            progress("Windows Packet Filter indiriliyor ve kuruluyor…");
            driverNeedsRestart = await InstallPacketFilterAsync(progress);
        }
        else
        {
            progress("Windows Packet Filter zaten kurulu.");
        }

        progress(autoStart ? "Windows başlangıcı ayarlanıyor…" : "Windows başlangıcı kapalı bırakılıyor…");
        SetStartup(autoStart);
        progress("Başlat menüsü ve masaüstü kısayolları hazırlanıyor…");
        CreateShortcuts(createDesktopShortcut);
        RegisterUninstaller();

        if (driverNeedsRestart)
            MessageBox.Show("ProxiFyre kurulumu Windows yeniden başlatması gerektirebilir.\n\nWindows'u yeniden başlattıktan sonra FiveDPI otomatik başlayacaktır.",
                "FiveDPI", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    internal static void LaunchInstalledApp()
    {
        if (!File.Exists(AppPath)) throw new IOException("FiveDPI uygulaması kurulamadı.");
        Process.Start(new ProcessStartInfo(AppPath) { UseShellExecute = true, Verb = "runas" });
    }

    internal static void Uninstall(Action<string>? progress = null)
    {
        progress?.Invoke("Windows başlangıç görevi kaldırılıyor…");
        try { SetStartup(false); } catch { }
        progress?.Invoke("Kısayollar kaldırılıyor…");
        RemoveShortcuts();
        progress?.Invoke("FiveDPI ve motorlar durduruluyor…");
        foreach (var name in new[] { "FiveDpi.DiscordOnly", "ciadpi", "ProxiFyre" })
        {
            foreach (var process in Process.GetProcessesByName(name))
            {
                try { if (!process.HasExited) process.Kill(entireProcessTree: true); } catch { }
                process.Dispose();
            }
        }

        progress?.Invoke("Windows kaldırma kaydı temizleniyor…");
        try { Registry.LocalMachine.DeleteSubKeyTree(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\FiveDPI", false); } catch { }
        var directory = InstallDirectory;
        progress?.Invoke("FiveDPI dosyaları siliniyor…");
        var command = $"/c ping 127.0.0.1 -n 2 > nul & rmdir /s /q \"{directory}\"";
        Process.Start(new ProcessStartInfo("cmd.exe", command)
        {
            UseShellExecute = false,
            CreateNoWindow = true
        });
    }

    private static async Task<bool> InstallPacketFilterAsync(Action<string> progress)
    {
        var tempPath = Path.Combine(Path.GetTempPath(), $"FiveDPI-ProxiFyre-{Version}.exe");
        try
        {
            using var client = new HttpClient { Timeout = TimeSpan.FromMinutes(5) };
            using var response = await client.GetAsync(DependencyUrl, HttpCompletionOption.ResponseHeadersRead);
            response.EnsureSuccessStatusCode();
            var total = response.Content.Headers.ContentLength ?? 0;
            await using (var source = await response.Content.ReadAsStreamAsync())
            await using (var target = File.Create(tempPath))
            {
                var buffer = new byte[1024 * 128];
                long read = 0;
                int count;
                while ((count = await source.ReadAsync(buffer)) > 0)
                {
                    await target.WriteAsync(buffer.AsMemory(0, count));
                    read += count;
                    if (total > 0) progress($"ProxiFyre indiriliyor… {read * 100 / total}%");
                }
            }

            await using (var file = File.OpenRead(tempPath))
            {
                var hash = Convert.ToHexString(await SHA256.HashDataAsync(file));
                if (!hash.Equals(DependencySha256, StringComparison.OrdinalIgnoreCase))
                    throw new CryptographicException("ProxiFyre indirilen dosyasının SHA-256 özeti beklenen değerle eşleşmedi.");
            }

            progress("ProxiFyre kurulumu çalıştırılıyor…");
            using var setup = Process.Start(new ProcessStartInfo(tempPath, "/quiet /norestart")
            {
                UseShellExecute = true,
                Verb = "runas"
            }) ?? throw new IOException("ProxiFyre kurulumu başlatılamadı.");
            await setup.WaitForExitAsync();
            if (setup.ExitCode is not 0 and not 3010)
                throw new IOException($"ProxiFyre kurulumu hata koduyla kapandı: {setup.ExitCode}");
            return setup.ExitCode == 3010;
        }
        finally
        {
            try { if (File.Exists(tempPath)) File.Delete(tempPath); } catch { }
        }
    }

    private static bool PacketFilterInstalled()
    {
        var driver = Path.Combine(Environment.SystemDirectory, "drivers", "ndisrd.sys");
        using var query = Process.Start(new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, "sc.exe"), "query NDISRD")
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        });
        if (query == null) return false;
        query.WaitForExit(3000);
        return query.ExitCode == 0 && File.Exists(driver);
    }

    private static void EnsurePayloadFiles()
    {
        var required = new[]
        {
            Path.Combine(InstallDirectory, "FiveDpi.DiscordOnly.exe"),
            Path.Combine(InstallDirectory, "engines", "byedpi", "ciadpi.exe"),
            Path.Combine(InstallDirectory, "engines", "proxifyre", "ProxiFyre.exe"),
            Path.Combine(InstallDirectory, "engines", "proxifyre", "socksify.dll")
        };
        var missing = required.Where(path => !File.Exists(path)).ToArray();
        if (missing.Length > 0)
            throw new IOException("Kurulum paketi eksik motor dosyaları içeriyor: " +
                string.Join(", ", missing.Select(Path.GetFileName)));
    }

    private static void SetStartup(bool enabled)
    {
        if (!enabled)
        {
            using var delete = RunSchtasks("/Delete", "/TN", TaskName, "/F");
            delete.WaitForExit(5000);
            return;
        }

        using var create = RunSchtasks("/Create", "/TN", TaskName, "/TR", $"\"{AppPath}\"",
            "/SC", "ONLOGON", "/RL", "HIGHEST", "/F");
        create.WaitForExit(5000);
        if (create.ExitCode != 0) throw new IOException("Windows başlangıç görevi oluşturulamadı.");
    }

    private static void CreateShortcuts(bool createDesktopShortcut)
    {
        CreateShortcut(StartMenuShortcutPath);
        if (createDesktopShortcut) CreateShortcut(DesktopShortcutPath);
    }

    private static void RemoveShortcuts()
    {
        try { if (File.Exists(DesktopShortcutPath)) File.Delete(DesktopShortcutPath); } catch { }
        try
        {
            if (File.Exists(StartMenuShortcutPath)) File.Delete(StartMenuShortcutPath);
            var directory = Path.GetDirectoryName(StartMenuShortcutPath);
            if (directory != null && Directory.Exists(directory) && !Directory.EnumerateFileSystemEntries(directory).Any())
                Directory.Delete(directory);
        }
        catch { }
    }

    private static void CreateShortcut(string shortcutPath)
    {
        var directory = Path.GetDirectoryName(shortcutPath)
            ?? throw new IOException("Kısayol klasörü bulunamadı.");
        Directory.CreateDirectory(directory);

        var shellType = Type.GetTypeFromProgID("WScript.Shell")
            ?? throw new IOException("Windows kısayol bileşeni bulunamadı.");
        var shell = Activator.CreateInstance(shellType)
            ?? throw new IOException("Windows kısayol bileşeni başlatılamadı.");
        object? shortcut = null;
        try
        {
            shortcut = shellType.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod,
                null, shell, [shortcutPath]);
            var createdShortcut = shortcut ?? throw new IOException("Windows kısayolu oluşturulamadı.");
            var shortcutType = createdShortcut.GetType();
            shortcutType.InvokeMember("TargetPath", BindingFlags.SetProperty, null, createdShortcut, [AppPath]);
            shortcutType.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, createdShortcut, [InstallDirectory]);
            shortcutType.InvokeMember("IconLocation", BindingFlags.SetProperty, null, createdShortcut, [$"{AppPath},0"]);
            shortcutType.InvokeMember("Description", BindingFlags.SetProperty, null, createdShortcut,
                ["FiveDPI — Discord-only bağlantı yardımcısı"]);
            shortcutType.InvokeMember("Save", BindingFlags.InvokeMethod, null, createdShortcut, null);
        }
        finally
        {
            if (shortcut != null && Marshal.IsComObject(shortcut)) Marshal.FinalReleaseComObject(shortcut);
            if (Marshal.IsComObject(shell)) Marshal.FinalReleaseComObject(shell);
        }
    }

    private static Process RunSchtasks(params string[] args)
    {
        var start = new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, "schtasks.exe"))
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };
        foreach (var arg in args) start.ArgumentList.Add(arg);
        return Process.Start(start) ?? throw new IOException("Windows görev zamanlayıcısı başlatılamadı.");
    }

    private static void RegisterUninstaller()
    {
        var source = Environment.ProcessPath;
        if (source != null && !Path.GetFullPath(source).Equals(Path.GetFullPath(SetupPath), StringComparison.OrdinalIgnoreCase))
            File.Copy(source, SetupPath, overwrite: true);

        using var key = Registry.LocalMachine.CreateSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\FiveDPI")
            ?? throw new IOException("Windows kaldırma kaydı oluşturulamadı.");
        key.SetValue("DisplayName", "FiveDPI — Discord-only");
        key.SetValue("DisplayVersion", Version);
        key.SetValue("Publisher", "FiveDPI community");
        key.SetValue("InstallLocation", InstallDirectory);
        key.SetValue("DisplayIcon", AppPath);
        key.SetValue("UninstallString", $"\"{SetupPath}\" /uninstall");
        key.SetValue("QuietUninstallString", $"\"{SetupPath}\" /uninstall");
        key.SetValue("NoModify", 1, RegistryValueKind.DWord);
        key.SetValue("NoRepair", 1, RegistryValueKind.DWord);
    }

    private static void EnsureNotRunning()
    {
        var running = Process.GetProcessesByName("FiveDpi.DiscordOnly").Any(process =>
        {
            try { return !process.HasExited; } catch { return false; }
            finally { process.Dispose(); }
        });
        if (running) throw new IOException("FiveDPI şu anda çalışıyor. Önce sistem tepsisinden kapatıp kurulumu tekrar başlat.");
    }
}
