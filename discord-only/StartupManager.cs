using System.Diagnostics;

namespace FiveDpi.DiscordOnly;

internal static class StartupManager
{
    private const string TaskName = "FiveDPI Discord-only";

    internal static bool IsEnabled()
    {
        using var process = StartSchtasks("/Query", "/TN", TaskName, "/FO", "LIST");
        process.WaitForExit(3000);
        return process.ExitCode == 0;
    }

    internal static void SetEnabled(bool enabled)
    {
        if (!enabled)
        {
            using var delete = StartSchtasks("/Delete", "/TN", TaskName, "/F");
            delete.WaitForExit(5000);
            if (delete.ExitCode != 0 && IsEnabled())
                throw new IOException("Windows başlangıç görevi silinemedi.");
            return;
        }

        var executable = Environment.ProcessPath;
        if (string.IsNullOrWhiteSpace(executable))
            throw new IOException("FiveDPI uygulama yolu bulunamadı.");

        using var create = StartSchtasks(
            "/Create", "/TN", TaskName, "/TR", $"\"{executable}\"",
            "/SC", "ONLOGON", "/RL", "HIGHEST", "/F");
        create.WaitForExit(5000);
        if (create.ExitCode != 0)
            throw new IOException("Windows başlangıç görevi oluşturulamadı.");
    }

    private static Process StartSchtasks(params string[] arguments)
    {
        var start = new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, "schtasks.exe"))
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };
        foreach (var argument in arguments) start.ArgumentList.Add(argument);
        return Process.Start(start) ?? throw new IOException("Windows görev zamanlayıcısı başlatılamadı.");
    }
}
