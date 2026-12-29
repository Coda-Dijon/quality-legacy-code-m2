namespace TicketOffice;

public class Booth
{
    private readonly LegacyPricing _pricing = new LegacyPricing();

    public string Quote(string type, int age, int groupSize, bool resident, DayOfWeek day) =>
        $"{_pricing.Calc(type, age, groupSize, resident, day) / 100} $ per person";
}
