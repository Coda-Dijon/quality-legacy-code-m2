namespace TicketOffice;

public class Booth
{
private readonly Pricing _pricing = new Pricing();

public string Quote(string type, int age, int groupSize, bool resident, DayOfWeek day) =>
    $"{_pricing.PriceFor(type, new Visit(age, groupSize, resident, day)) / 100} $ per person";
}
