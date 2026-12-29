namespace NedryFence;

public class ControlRoom
{
    private readonly FenceController _fences = new FenceController();

    public void StartMaintenance(string fenceName, string operatorName) =>
        _fences.ShutDown(fenceName, operatorName);
}
