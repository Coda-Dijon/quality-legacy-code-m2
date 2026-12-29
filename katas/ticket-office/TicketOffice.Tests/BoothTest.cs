using Xunit;

namespace TicketOffice.Tests;

public class BoothTest
{
    [Fact]
    public void Quotes_an_adult_on_monday() =>
        Assert.Equal("100 $ per person", new Booth().Quote("DAY", 30, 1, false, DayOfWeek.Monday));
}
