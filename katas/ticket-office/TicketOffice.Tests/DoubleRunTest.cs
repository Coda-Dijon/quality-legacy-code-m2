using Xunit;

namespace TicketOffice.Tests;

public class DoubleRunTest
{
    [Fact]
    public void Both_versions_disagree_on_some_visits()
    {
        var pricing = new Pricing();

        foreach (var visit in AllVisits()) pricing.PriceFor("DAY", visit);

        Assert.Equal(4128, pricing.Differences.Count); // 2 causes: groups of 10, residents on Wednesdays
    }

    private static IEnumerable<Visit> AllVisits() =>
        from age in Enumerable.Range(0, 100)
        from groupSize in Enumerable.Range(1, 30)
        from resident in new[] { true, false }
        from day in Enum.GetValues<DayOfWeek>()
        select new Visit(age, groupSize, resident, day);
}
