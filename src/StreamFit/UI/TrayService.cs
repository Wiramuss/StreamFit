using System;
using System.Windows;
using StreamFit.Core;
using WF = System.Windows.Forms;

namespace StreamFit.UI;

public sealed class TrayService : IDisposable
{
    readonly WF.NotifyIcon _icon;
    readonly Action _open, _togglePause, _restore, _exit;
    readonly Func<bool> _isWatching;

    public TrayService(Action open, Action togglePause, Func<bool> isWatching, Action restore, Action exit)
    {
        _open = open; _togglePause = togglePause; _isWatching = isWatching; _restore = restore; _exit = exit;
        var res = Application.GetResourceStream(new Uri("pack://application:,,,/Assets/streamfit.ico"));
        _icon = new WF.NotifyIcon { Icon = new System.Drawing.Icon(res.Stream), Visible = true, Text = "StreamFit" };
        _icon.MouseClick += (_, e) => { if (e.Button == WF.MouseButtons.Left) _open(); };
        Rebuild();
    }

    /// <summary>Rebuilds the menu (labels depend on language and pause state).</summary>
    public void Rebuild()
    {
        var menu = new WF.ContextMenuStrip();
        menu.Items.Add(Loc.Get("Tray.Open"), null, (_, _) => _open());
        menu.Items.Add(Loc.Get(_isWatching() ? "Tray.Pause" : "Tray.Resume"), null, (_, _) => { _togglePause(); Rebuild(); });
        menu.Items.Add(Loc.Get("Tray.Restore"), null, (_, _) => _restore());
        menu.Items.Add(new WF.ToolStripSeparator());
        menu.Items.Add(Loc.Get("Tray.Exit"), null, (_, _) => _exit());
        var old = _icon.ContextMenuStrip;
        _icon.ContextMenuStrip = menu;
        old?.Dispose();
    }

    public void Dispose()
    {
        _icon.Visible = false;
        _icon.Dispose();
    }
}
