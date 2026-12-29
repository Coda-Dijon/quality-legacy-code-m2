namespace TicketOffice;

public class LegacyPricing
{
    // price for ONE person, in cents
    public int Calc(string type, int a, int nb, bool res, DayOfWeek d)
    {
        int p = 0;
        if (type == "DAY")
        {
            if (a < 4) { p = 0; }
            else
            {
                if (a < 13) { p = 6000; }
                else
                {
                    if (a >= 65) { p = 8000; }
                    else { p = 10000; }
                }
                if (d == DayOfWeek.Saturday || d == DayOfWeek.Sunday) { p = p + 1500; }
                if (res && d == DayOfWeek.Wednesday) { p = p / 2; }
                if (nb > 10) { p = p - p * 20 / 100; }
            }
        }
        else if (type == "SAFARI")
        {
            if (a < 12) { return -1; }
            p = 15000;
            if (nb > 10) { p = p - p * 20 / 100; }
            if (res) { p = p - 1000; }
        }
        return p;
    }
}
