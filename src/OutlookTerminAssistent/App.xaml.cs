using System.Threading;
using System.Windows;
using OutlookTerminAssistent.Services;

namespace OutlookTerminAssistent;

public partial class App : System.Windows.Application
{
    private const string InstanceMutexName = @"Local\OutlookTerminAssistent";
    private static Mutex? _instanceMutex;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // A second process would create duplicate countdowns and duplicate alarms.
        // The application uses one stable identity and must never start a second alarm process.
        _instanceMutex = new Mutex(
            initiallyOwned: true,
            name: InstanceMutexName,
            createdNew: out var createdNew);

        if (!createdNew)
        {
            _instanceMutex.Dispose();
            _instanceMutex = null;
            System.Windows.MessageBox.Show(
                "Der Outlook Termin Assistent läuft bereits. Öffne das vorhandene Fenster über das Infobereichssymbol.",
                "Outlook Termin Assistent",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
            Shutdown();
            return;
        }
        DispatcherUnhandledException += (_, args) =>
        {
            DiagnosticsLog.Write("UnhandledDispatcherException", args.Exception);
            System.Windows.MessageBox.Show(
                "Ein unerwarteter Fehler ist aufgetreten. Die Anwendung wird sicher beendet. " +
                "Technische Diagnosedaten wurden lokal gespeichert.",
                "Outlook Termin Assistent",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            // Do not swallow an unhandled UI exception and continue in an unknown state.
            args.Handled = false;
        };

        AppDomain.CurrentDomain.UnhandledException += (_, args) =>
        {
            if (args.ExceptionObject is Exception exception)
            {
                DiagnosticsLog.Write("UnhandledAppDomainException", exception);
            }
        };

        TaskScheduler.UnobservedTaskException += (_, args) =>
        {
            DiagnosticsLog.Write("UnobservedTaskException", args.Exception);
            args.SetObserved();
        };

        var settings = AppSettingsStore.Load();
        if (e.Args.Any(argument => string.Equals(argument, "--background", StringComparison.OrdinalIgnoreCase)))
        {
            settings.RunInBackground = true;
            try
            {
                AppSettingsStore.Save(settings);
            }
            catch (Exception ex)
            {
                DiagnosticsLog.Write("InitialBackgroundModeSaveFailed", ex);
            }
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
