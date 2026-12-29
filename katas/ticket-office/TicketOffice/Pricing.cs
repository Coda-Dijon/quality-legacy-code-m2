namespace TicketOffice;

public class Pricing
{
    private readonly LegacyPricing _legacy = new();

private readonly DayPricing _day = new();

public List<string> Differences { get; } = [];

public int PriceFor(string type, Visit visit)
{
    var legacy = _legacy.Calc(type, visit.Age, visit.GroupSize, visit.Resident, visit.Day);
    if (type == "DAY") Compare(visit, legacy, _day.PriceFor(visit));

    return legacy;
}

private void Compare(Visit visit, int legacy, int candidate)
{
    if (legacy != candidate) Differences.Add($"{visit}: legacy {legacy}, new {candidate}");
}
}
