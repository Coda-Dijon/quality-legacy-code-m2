namespace TicketOffice;

public class Pricing
{
    private readonly LegacyPricing _legacy = new();

    public int PriceFor(string type, Visit visit) =>
        _legacy.Calc(type, visit.Age, visit.GroupSize, visit.Resident, visit.Day);
}
