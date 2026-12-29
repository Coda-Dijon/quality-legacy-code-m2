namespace NedryFence.Hardware;

public static class WeatherStation
{
    public static bool IsStormy() => throw new NotOnTheIslandException("The weather station");
}
