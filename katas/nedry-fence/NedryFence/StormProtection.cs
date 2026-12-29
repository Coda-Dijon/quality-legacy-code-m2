namespace NedryFence;

public class StormProtection
{
    private const int BreakerLimit = 12_000;

    public int Adjust(int volts, bool stormy) =>
        stormy ? Math.Min(volts * 2, BreakerLimit) : volts;
}
