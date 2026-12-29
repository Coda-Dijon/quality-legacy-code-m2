namespace TicketOffice;

public class DayPricing
{
    private const int WeekendSupplement = 1500;
    private const int GroupThreshold = 11; // same as legacy, the brochure says 10

    public int PriceFor(Visit visit)
    {
        if (visit.Age < 4) return 0;

        var price = BasePrice(visit.Age);
        if (IsWeekend(visit.Day)) price += WeekendSupplement;
        if (visit.Resident && visit.Day == DayOfWeek.Wednesday) price /= 2;
        if (visit.GroupSize >= GroupThreshold) price = price * 80 / 100;

        return price;
    }

    private static int BasePrice(int age) => age switch
    {
        < 13 => 6000,
        < 65 => 10000,
        _ => 8000
    };

    private static bool IsWeekend(DayOfWeek day) => day is DayOfWeek.Saturday or DayOfWeek.Sunday;
}
