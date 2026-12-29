namespace TicketOffice;

public class Pricing
{
    private readonly LegacyPricing _legacy = new();
    private readonly DayPricing _day = new();

    public int PriceFor(string type, Visit visit) => type switch
    {
        "DAY" => _day.PriceFor(visit),
        _ => _legacy.Calc(type, visit.Age, visit.GroupSize, visit.Resident, visit.Day)
    };
}
