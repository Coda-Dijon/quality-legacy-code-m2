using Xunit;

namespace TicketOffice.Tests;

public class DoubleRunTest
{
[Fact]
public void Day_tickets_cost_the_same_with_both_versions()
{
    foreach (var visit in AllVisits())
        Assert.Equal(
            new LegacyPricing().Calc("DAY", visit.Age, visit.GroupSize, visit.Resident, visit.Day),
            new Pricing().PriceFor("DAY", visit));
}

    private static IEnumerable<Visit> AllVisits() =>
        from age in Enumerable.Range(0, 100)
        from groupSize in Enumerable.Range(1, 30)
        from resident in new[] { true, false }
        from day in Enum.GetValues<DayOfWeek>()
        select new Visit(age, groupSize, resident, day);
}
