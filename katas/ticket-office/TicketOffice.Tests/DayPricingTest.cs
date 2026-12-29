using Xunit;

namespace TicketOffice.Tests;

public class DayPricingTest
{
    private static readonly Visit AnAdultOnMonday = new(Age: 30, GroupSize: 1, Resident: false, DayOfWeek.Monday);

    [Theory]
    [InlineData(3, 0)]
    [InlineData(4, 6000)]
    [InlineData(12, 6000)]
    [InlineData(13, 10000)]
    [InlineData(64, 10000)]
    [InlineData(65, 8000)]
    public void Depends_on_age(int age, int expected) =>
        Assert.Equal(expected, PriceOf(AnAdultOnMonday with { Age = age }));

    [Theory]
    [InlineData(DayOfWeek.Friday, 10000)]
    [InlineData(DayOfWeek.Saturday, 11500)]
    [InlineData(DayOfWeek.Sunday, 11500)]
    public void Costs_more_on_weekends(DayOfWeek day, int expected) =>
        Assert.Equal(expected, PriceOf(AnAdultOnMonday with { Day = day }));

[Theory]
[InlineData(true, DayOfWeek.Wednesday, 5000)]
[InlineData(true, DayOfWeek.Thursday, 10000)]
[InlineData(false, DayOfWeek.Wednesday, 10000)]
public void Is_half_price_for_residents_on_wednesdays(bool resident, DayOfWeek day, int expected) =>
    Assert.Equal(expected, PriceOf(AnAdultOnMonday with { Resident = resident, Day = day }));

[Theory]
[InlineData(10, 10000)] // known bug, kept during the migration
[InlineData(11, 8000)]
public void Is_reduced_for_groups(int groupSize, int expected) =>
    Assert.Equal(expected, PriceOf(AnAdultOnMonday with { GroupSize = groupSize }));

    [Fact]
    public void Stays_free_for_toddlers_on_weekends() =>
        Assert.Equal(0, PriceOf(AnAdultOnMonday with { Age = 3, Day = DayOfWeek.Sunday }));

    private static int PriceOf(Visit visit) => new DayPricing().PriceFor(visit);
}
