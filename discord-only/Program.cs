using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace FiveDpi.DiscordOnly;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new TrayContext());
    }
}

internal sealed class TrayContext : ApplicationContext
{
    private readonly NotifyIcon icon;
    private readonly EngineController controller = new();
    private readonly CancellationTokenSource lifetime = new();
    private readonly Icon trayIcon;
    private readonly ToolStripMenuItem startupItem;
    private readonly ToolStripMenuItem globalItem;
    private readonly ToolStripMenuItem uninstallItem;
    private bool globalMode;
    private bool closing;

    internal TrayContext()
    {
        var menu = new ContextMenuStrip();
        menu.Items.Add("Durumu göster", null, (_, _) => ShowStatus());
        globalItem = new ToolStripMenuItem("Tüm interneti yönlendir (geçici)")
        {
            CheckOnClick = true,
            Enabled = false,
            ToolTipText = "Açıldığında web tarayıcıları da FiveDPI üzerinden geçer."
        };
        globalItem.Click += ToggleGlobalMode;
        menu.Items.Add(globalItem);
        startupItem = new ToolStripMenuItem("Windows ile başlat")
        {
            Checked = StartupManager.IsEnabled(),
            CheckOnClick = true
        };
        startupItem.Click += ToggleStartup;
        menu.Items.Add(startupItem);
        menu.Items.Add(new ToolStripSeparator());
        uninstallItem = new ToolStripMenuItem("FiveDPI'ı kaldır");
        uninstallItem.Click += ConfirmUninstall;
        menu.Items.Add(uninstallItem);
        menu.Items.Add("Durdur ve çık", null, (_, _) => Exit());

        trayIcon = Icon.ExtractAssociatedIcon(Environment.ProcessPath ?? "") ?? SystemIcons.Application;
        icon = new NotifyIcon
        {
            Icon = trayIcon,
            Text = "FiveDPI — Discord-only",
            Visible = true,
            ContextMenuStrip = menu
        };

        _ = StartAsync();
    }

    private void ShowStatus()
    {
        var message = globalMode
            ? "FiveDPI açık. Tüm internet TCP trafiği yönlendiriliyor; yerel ağ doğrudan kalıyor."
            : "FiveDPI açık. Yalnızca Discord yönlendiriliyor; tarayıcılar ve diğer uygulamalar doğrudan kalıyor.";
        MessageBox.Show(message, "FiveDPI", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private async void ToggleGlobalMode(object? sender, EventArgs args)
    {
        var requested = globalItem.Checked;
        if (requested)
        {
            var answer = MessageBox.Show(
                "Bu ayar tarayıcılar dahil internet TCP trafiğini FiveDPI üzerinden geçirir ve bağlantıyı yavaşlatabilir.\n\n" +
                "Sadece geçici erişim gerektiğinde açıp işin bitince kapat. Devam edilsin mi?",
                "Tüm internet modu", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (answer != DialogResult.Yes)
            {
                globalItem.Checked = false;
                return;
            }
        }

        globalItem.Enabled = false;
        startupItem.Enabled = false;
        try
        {
            await controller.RestartAsync(SetText, lifetime.Token, requested);
            globalMode = requested;
            icon.ShowBalloonTip(2200, "FiveDPI", requested
                ? "Tüm internet TCP modu açıldı. İşin bitince tepsiden kapat."
                : "Discord-only moda dönüldü.", ToolTipIcon.Info);
        }
        catch (OperationCanceledException) when (closing) { }
        catch (Exception ex)
        {
            globalItem.Checked = globalMode;
            var restored = false;
            try
            {
                await controller.StartAsync(SetText, lifetime.Token, globalMode);
                restored = true;
            }
            catch { }
            MessageBox.Show(ex.Message + (restored
                ? "\n\nÖnceki bağlantı modu geri yüklendi."
                : "\n\nÖnceki bağlantı modu geri yüklenemedi; FiveDPI kapatıldı."),
                "FiveDPI modu değiştirilemedi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            if (!restored) Exit();
        }
        finally
        {
            if (!closing)
            {
                globalItem.Enabled = true;
                startupItem.Enabled = true;
            }
        }
    }

    private void ToggleStartup(object? sender, EventArgs args)
    {
        try
        {
            StartupManager.SetEnabled(startupItem.Checked);
            icon.ShowBalloonTip(1800, "FiveDPI", startupItem.Checked
                ? "Windows açıldığında otomatik başlayacak."
                : "Otomatik başlangıç kapatıldı.", ToolTipIcon.Info);
        }
        catch (Exception ex)
        {
            startupItem.Checked = !startupItem.Checked;
            MessageBox.Show(ex.Message, "FiveDPI", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ConfirmUninstall(object? sender, EventArgs args)
    {
        if (closing) return;

        var answer = MessageBox.Show(
            "FiveDPI ve ayarları bilgisayarından kaldırılacak.\n\n" +
            "Windows Packet Filter sürücüsü ve ProxiFyre bileşeni ayrı bir sistem bileşeni olduğu için korunabilir.\n\n" +
            "Devam etmek istiyor musun?",
            "FiveDPI'ı kaldır",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2);
        if (answer != DialogResult.Yes) return;

        var setupPath = Path.Combine(AppContext.BaseDirectory, "FiveDPI-Setup.exe");
        if (!File.Exists(setupPath))
        {
            MessageBox.Show(
                "Kaldırma programı bulunamadı. FiveDPI'ı Windows'un Uygulamalar ve özellikler ekranından kaldırabilirsin.",
                "FiveDPI kaldırılamadı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        uninstallItem.Enabled = false;
        globalItem.Enabled = false;
        startupItem.Enabled = false;
        icon.ShowBalloonTip(2200, "FiveDPI", "Kaldırma işlemi başlatılıyor…", ToolTipIcon.Info);

        try
        {
            // Stop the engines before the elevated uninstaller removes Program Files.
            lifetime.Cancel();
            controller.Dispose();
            Process.Start(new ProcessStartInfo(setupPath, "/uninstall /confirmed")
            {
                UseShellExecute = true,
                Verb = "runas"
            });
            closing = true;
            icon.Visible = false;
            icon.Dispose();
            trayIcon.Dispose();
            ExitThread();
        }
        catch (Exception ex)
        {
            uninstallItem.Enabled = true;
            globalItem.Enabled = true;
            startupItem.Enabled = true;
            MessageBox.Show(ex.Message, "FiveDPI kaldırılamadı", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task StartAsync()
    {
        try
        {
            await controller.StartAsync(message => SetText(message), lifetime.Token);
            globalItem.Enabled = true;
            icon.ShowBalloonTip(2500, "FiveDPI hazır", "Yalnızca Discord yönlendiriliyor.", ToolTipIcon.Info);
        }
        catch (OperationCanceledException) when (closing) { }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message + "\n\nSistem DNS'i, hosts dosyası ve sistem proxy'si değiştirilmedi.",
                "FiveDPI başlatılamadı", MessageBoxButtons.OK, MessageBoxIcon.Error);
            Exit();
        }
    }

    private void SetText(string text)
    {
        if (closing) return;
        icon.Text = text.Length > 63 ? text[..63] : text;
    }

    private void Exit()
    {
        if (closing) return;
        closing = true;
        lifetime.Cancel();
        controller.Dispose();
        icon.Visible = false;
        icon.Dispose();
        trayIcon.Dispose();
        ExitThread();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing && !closing) Exit();
        base.Dispose(disposing);
    }
}
