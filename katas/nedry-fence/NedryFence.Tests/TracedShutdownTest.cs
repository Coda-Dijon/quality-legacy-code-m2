using Xunit;

namespace NedryFence.Tests;

public class TracedShutdownTest
{
    private readonly ShutdownLog _log = new();
    private readonly FakeFences _fences = new();
    private readonly TracedShutdown _traced;

    public TracedShutdownTest() =>
        _traced = new TracedShutdown(_fences, _log, () => new DateTime(1993, 6, 11, 21, 30, 0));

    [Fact]
    public void Records_who_shut_down_which_fence_and_when()
    {
        _traced.ShutDown("Paddock 9", "Arnold");

        Assert.Equal(["1993-06-11 21:30 Arnold shut down Paddock 9"], _log.Entries);
    }

    [Fact]
    public void Still_shuts_the_fence_down()
    {
        _traced.ShutDown("Paddock 9", "Arnold");

        Assert.Equal(["Paddock 9 by Arnold"], _fences.ShutDowns);
    }

    private class FakeFences : IShutDownFences
    {
        public List<string> ShutDowns { get; } = [];

        public void ShutDown(string fenceName, string operatorName) =>
            ShutDowns.Add($"{fenceName} by {operatorName}");
    }
}
