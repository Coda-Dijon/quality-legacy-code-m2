using NedryFence;
using Xunit;

namespace NedryFence.Tests;

public class ShutdownLogTest
{
    [Fact]
    public void Records_who_shut_down_which_fence_and_when()
    {
        var log = new ShutdownLog();

        log.Record("Paddock 9", "Arnold", new DateTime(1993, 6, 11, 21, 30, 0));

        Assert.Equal(["1993-06-11 21:30 Arnold shut down Paddock 9"], log.Entries);
    }
}
