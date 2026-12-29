namespace NedryFence;

public class ControlRoom
{
    private readonly IShutDownFences _fences =
        new TracedShutdown(new FenceController(), new ShutdownLog(), () => DateTime.Now);

    public void StartMaintenance(string fenceName, string operatorName) =>
        _fences.ShutDown(fenceName, operatorName);
}
