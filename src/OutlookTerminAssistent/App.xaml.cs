using System.Windows;

namespace OutlookTerminAssistent;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        DispatcherUnhandledException += (_, args) =>
        {
            MessageBox.Show(
                $"Unerwarteter Fehler:\n{args.Exception.Message}",
                "Outlook Termin Assistent",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            args.Handled = true;
        };
    }
}
