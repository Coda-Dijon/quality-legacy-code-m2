namespace NedryFence.Hardware;

public class NotOnTheIslandException : Exception
{
    public NotOnTheIslandException(string equipment)
        : base($"{equipment} only answers on Isla Nublar, not in a unit test.")
    {
    }
}
