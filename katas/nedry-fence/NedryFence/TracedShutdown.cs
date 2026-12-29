namespace NedryFence;

public class TracedShutdown : IShutDownFences
{
    private readonly IShutDownFences _fences;
    private readonly ShutdownLog _log;
    private readonly Func<DateTime> _now;

    public TracedShutdown(IShutDownFences fences, ShutdownLog log, Func<DateTime> now)
    {
        _fences = fences;
        _log = log;
        _now = now;
    }

    public void ShutDown(string fenceName, string operatorName)
    {
        _log.Record(fenceName, operatorName, _now());
        _fences.ShutDown(fenceName, operatorName);
    }
}
