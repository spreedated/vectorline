using Avalonia.Controls;
using Microsoft.Extensions.Logging;
using neXn.Ui.Avalonia;
using Serilog.Extensions.Logging;
using System.IO;
using VectorLine.Logic;
using VectorLine.ViewModels;

namespace VectorLine.Views;

public partial class Overlay : Window
{
    private readonly ILogger _logger;
    private OverlayViewModel _vm;
    private WindowDragHandler dragHandler;
    private WindowManager wm;

    public Overlay()
    {
        this.InitializeComponent();
        _logger = new SerilogLoggerProvider().CreateLogger(nameof(Overlay));
    }

    private void Window_Opened(object sender, System.EventArgs e)
    {
        _vm = new OverlayViewModel()
        {
            Instance = this
        };

        this.DataContext = _vm;
        this.wm = new(this);

        this.dragHandler = new(this)
        {
            IsEnabled = true
        };
        this.dragHandler.PointerReleased += (s, e) =>
        {
            Globals.UserConfig.RuntimeConfiguration.WindowLocation = new(this.Position.X, this.Position.Y);
            Globals.UserConfig.Save();
        };

        if (Globals.UserConfig != null)
        {
            this.wm.RestoreWindowLocation(Globals.UserConfig.RuntimeConfiguration.WindowLocation);
        }
    }
}