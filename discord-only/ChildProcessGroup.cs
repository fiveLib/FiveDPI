using System.Diagnostics;

namespace FiveDpi.DiscordOnly;

internal sealed class ChildProcessGroup : IDisposable
{
    private readonly List<Process> children = [];
    private int disposed;

    internal Process Start(string path, IEnumerable<string> arguments, Action<string>? output = null)
    {
        var start = new ProcessStartInfo(path)
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            WorkingDirectory = Path.GetDirectoryName(path)!,
            RedirectStandardOutput = output != null,
            RedirectStandardError = output != null
        };
        foreach (var argument in arguments) start.ArgumentList.Add(argument);

        var process = Process.Start(start) ?? throw new IOException($"Başlatılamadı: {path}");
        lock (children) children.Add(process);
        if (output != null)
        {
            process.OutputDataReceived += (_, e) => { if (e.Data != null) output(e.Data); };
            process.ErrorDataReceived += (_, e) => { if (e.Data != null) output(e.Data); };
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();
        }
        return process;
    }

    public void Dispose()
    {
        if (Interlocked.Exchange(ref disposed, 1) != 0) return;
        Process[] snapshot;
        lock (children) snapshot = children.ToArray();
        foreach (var process in snapshot)
        {
            try { if (!process.HasExited) process.Kill(entireProcessTree: true); } catch { }
        }
        foreach (var process in snapshot)
        {
            try { process.WaitForExit(3000); } catch { }
            process.Dispose();
        }
    }
}
