using Avalonia;
using Microsoft.Extensions.Logging;
using Serilog;
using Serilog.Events;
using Serilog.Extensions.Logging;
using System;
using System.IO;
using VectorLine.Logic;

namespace VectorLine
{
    internal static class Program
    {
        private readonly static LogEventLevel minimumLevel = LogEventLevel.Verbose;
        private static Microsoft.Extensions.Logging.ILogger _logger;

        [STAThread]
        public static void Main(string[] args)
        {
            SetupLogger();
            _logger.LogTrace("Logger established");

            Globals.AppLocalBaseUserPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "neXn-Systems", "VectorLine");

            Globals.UserConfig = new(new(Path.Combine(Globals.AppLocalBaseUserPath, "config.json"))
            {
                Autoload = false
            });
            Globals.UserConfig.Load().Wait();
            _logger.LogTrace("Config loaded");


            _logger.LogTrace("Loading/building app...");
            BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
        }

        public static AppBuilder BuildAvaloniaApp()
        {
            return AppBuilder.Configure<App>()
                        .UsePlatformDetect()
                        .WithInterFont()
                        .LogToTrace();
        }

        private static void SetupLogger()
        {
            Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Verbose()
            .Enrich.FromLogContext()
            .WriteTo.Debug(restrictedToMinimumLevel: minimumLevel)
            .Enrich.WithProperty("Application", typeof(Program).Assembly.GetName().Name)
            .CreateLogger();

            _logger = new SerilogLoggerProvider().CreateLogger("Program");
        }
    }
}
