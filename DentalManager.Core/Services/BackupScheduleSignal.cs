namespace DentalManager.API.Services;

public class BackupScheduleSignal
{
    private CancellationTokenSource _cts = new();

    public CancellationToken Token
    {
        get
        {
            lock (_cts)
            {
                return _cts.Token;
            }
        }
    }

    public void NotifySettingsChanged()
    {
        lock (_cts)
        {
            var old = _cts;
            _cts = new CancellationTokenSource();
            old.Cancel();
            old.Dispose();
        }
    }
}