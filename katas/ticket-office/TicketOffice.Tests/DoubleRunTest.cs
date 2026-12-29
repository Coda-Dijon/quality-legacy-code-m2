using Xunit;

namespace TicketOffice.Tests;

public class DoubleRunTest
{
    [Fact]
    public void Day_tickets_cost_the_same_with_both_versions()
    {
        var pricing = new Pricing();

        foreach (var visit in AllVisits()) pricing.PriceFor("DAY", visit);

        Assert.Empty(pricing.Differences);
    }

    private static IEnumerable<Visit> AllVisits() =>
        from age in Enumerable.Range(0, 100)
        from groupSize in Enumerable.Range(1, 30)
        from resident in new[] { true, false }
        from day in Enum.GetValues<DayOfWeek>()
        select new Visit(age, groupSize, resident, day);
}
