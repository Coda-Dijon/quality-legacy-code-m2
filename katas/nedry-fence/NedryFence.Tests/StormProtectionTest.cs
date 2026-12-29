using Xunit;

namespace NedryFence.Tests;

public class StormProtectionTest
{
    private readonly StormProtection _storm = new();

    [Fact]
    public void Keeps_the_voltage_in_calm_weather() => Assert.Equal(7000, _storm.Adjust(7000, stormy: false));

    [Fact]
    public void Doubles_the_voltage_during_a_storm() => Assert.Equal(6000, _storm.Adjust(3000, stormy: true));

    [Fact]
    public void Never_exceeds_the_breaker_limit() => Assert.Equal(12000, _storm.Adjust(7000, stormy: true));

    [Fact]
    public void Never_powers_a_damaged_fence() => Assert.Equal(0, _storm.Adjust(0, stormy: true));
}
