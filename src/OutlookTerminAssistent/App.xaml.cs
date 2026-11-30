using System.Windows;
using OutlookTerminAssistent.Services;

namespace OutlookTerminAssistent;

public partial class App : System.Windows.Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        DispatcherUnhandledException += (_, args) =>
        {
            System.Windows.MessageBox.Show(
                $"Unerwarteter Fehler:\\n{args.Exception.Message}",
                "Outlook Termin Assistent",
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
}
