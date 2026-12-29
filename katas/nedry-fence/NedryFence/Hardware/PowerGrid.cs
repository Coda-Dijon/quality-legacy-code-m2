namespace NedryFence.Hardware;

public class PowerGrid
{
    private PowerGrid()
    {
    }

    public static PowerGrid Connect() => throw new NotOnTheIslandException("The power grid");

    public void Apply(string fenceName, int volts) => throw new NotOnTheIslandException("The power grid");

    public List<string> FenceNames() => throw new NotOnTheIslandException("The power grid");
}
