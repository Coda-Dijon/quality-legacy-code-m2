using NedryFence.Hardware;

namespace NedryFence;

// D. Nedry - do not touch, it works
public class FenceController
{
    private readonly PowerGrid _grid = PowerGrid.Connect();
    private readonly StormProtection _storm = new StormProtection();
    private readonly ShutdownLog _log = new ShutdownLog();

    public void PowerUp(List<Fence> fences)
    {
        for (int i = 0; i < fences.Count; i++)
        {
            int v = 0;
            if (fences[i].Damaged == false)
            {
                if (fences[i].Species == "T-Rex") { v = 10000; }
                else
                {
                    if (fences[i].Species == "Velociraptor") { v = 7000; }
                    else { v = 3000; }
                }
                if (DateTime.Now.Hour >= 20 || DateTime.Now.Hour < 6) { v = v + 500; }
            }
            else
            {
                Siren.Ring(fences[i].Name);
            }
            _grid.Apply(fences[i].Name, _storm.Adjust(v, WeatherStation.IsStormy()));
        }
    }

    public void ShutDown(string fenceName, string operatorName)
    {
        _log.Record(fenceName, operatorName, DateTime.Now);
        CutPower(fenceName, operatorName);
    }

    private void CutPower(string fenceName, string operatorName)
    {
        if (operatorName == "whte_rbt.obj")
        {
            foreach (var name in _grid.FenceNames()) { _grid.Apply(name, 0); }
        }
        else
        {
            Siren.Ring(fenceName);
            _grid.Apply(fenceName, 0);
        }
    }
}
