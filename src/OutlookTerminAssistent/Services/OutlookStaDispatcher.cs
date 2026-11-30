using System.Globalization;
using System.Windows.Threading;

namespace OutlookTerminAssistent.Services;

/// <summary>
/// Owns one long-lived STA thread with a real WPF Dispatcher message pump.
/// Outlook COM calls are queued and executed serially on that apartment.
/// </summary>
internal sealed class OutlookStaDispatcher : IDisposable
{
    private readonly Thread _thread;
    private readonly ManualResetEventSlim _ready = new(false);
    private Dispatcher? _dispatcher;
    private int _disposed;

    public OutlookStaDispatcher()
    {
        var culture = CultureInfo.CurrentCulture;
        var uiCulture = CultureInfo.CurrentUICulture;

        _thread = new Thread(() =>
        {
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = uiCulture;

            _dispatcher = Dispatcher.CurrentDispatcher;
            _ready.Set();

            // Keep the STA alive and pump Windows/COM messages between requests.
            Dispatcher.Run();
        })
        {
            IsBackground = true,
            Name = "Outlook COM STA dispatcher"
        };

        _thread.SetApartmentState(ApartmentState.STA);
        _thread.Start();
        _ready.Wait();
    }

    public Task<T> InvokeAsync<T>(Func<T> action)
    {
        ArgumentNullException.ThrowIfNull(action);

        if (Volatile.Read(ref _disposed) != 0)
        {
            return Task.FromException<T>(
                new ObjectDisposedException(nameof(OutlookStaDispatcher)));
        }

        var dispatcher = _dispatcher;
        if (dispatcher is null || dispatcher.HasShutdownStarted || dispatcher.HasShutdownFinished)
        {
            return Task.FromException<T>(
                new InvalidOperationException("Der Outlook-COM-Thread ist nicht mehr verfügbar."));
        }

        try
        {
            return dispatcher.InvokeAsync(action, DispatcherPriority.Background).Task;
        }
        catch (Exception ex)
        {
            return Task.FromException<T>(ex);
        }
    }

    public void Dispose()
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0)
        {
            return;
        }

        var dispatcher = _dispatcher;
        if (dispatcher is not null &&
            !dispatcher.HasShutdownStarted &&
            !dispatcher.HasShutdownFinished)
        {
            dispatcher.BeginInvokeShutdown(DispatcherPriority.Background);
        }

        // The thread is a background thread. Do not block the reminder UI while
        // Outlook finishes a call that may currently be waiting on its own UI.
        GC.SuppressFinalize(this);
    }
}
