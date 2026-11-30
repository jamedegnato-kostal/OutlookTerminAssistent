using System.Threading;
using System.Windows;
using OutlookTerminAssistent.Services;

namespace OutlookTerminAssistent;

public partial class App : System.Windows.Application
{
    private const string InstanceMutexName = @"Local\OutlookTerminAssistent.KostalEdition";
    private static Mutex? _instanceMutex;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // A second process would create duplicate countdowns and duplicate alarms.
        // Keep this guard edition-specific so the generic and KOSTAL builds can coexist.
        _instanceMutex = new Mutex(
            initiallyOwned: true,
            name: InstanceMutexName,
            createdNew: out var createdNew);

        if (!createdNew)
        {
            _instanceMutex.Dispose();
            _instanceMutex = null;
            System.Windows.MessageBox.Show(
                "Die KOSTAL Edition läuft bereits. Öffne das vorhandene Fenster über das Infobereichssymbol.",
                "Outlook Termin Assistent – KOSTAL Edition",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
            Shutdown();
            return;
        }
        DispatcherUnhandledException += (_, args) =>
        {
            System.Windows.MessageBox.Show(
                $"Unerwarteter Fehler:\n{args.Exception.Message}",
                "Outlook Termin Assistent – KOSTAL Edition",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            args.Handled = true;
        };

        var settings = AppSettingsStore.Load();
        if (e.Args.Any(argument => string.Equals(argument, "--background", StringComparison.OrdinalIgnoreCase)))
        {
            settings.RunInBackground = true;
            AppSettingsStore.Save(settings);
        }

        // Create the window immediately. The Outlook STA dispatcher is initialized
        // lazily after the first frame is shown, so COM startup cannot hold up WPF.
        var window = new MainWindow(settings);
        MainWindow = window;

        if (settings.RunInBackground)
        {
            window.PrepareForBackgroundStartup();
        }

        window.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        if (_instanceMutex is not null)
        {
            try
            {
                _instanceMutex.ReleaseMutex();
            }
            finally
            {
                _instanceMutex.Dispose();
                _instanceMutex = null;
            }
        }

        base.OnExit(e);
    }
}
