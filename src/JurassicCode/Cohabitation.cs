namespace JurassicCode;

public class Cohabitation
{
    public bool IsSafe(Species newcomer, IEnumerable<Species> occupants) =>
        occupants.All(occupant => AreSafe(newcomer, occupant));

    private static bool AreSafe(Species one, Species other)
    {
        if (one == Species.TRex || other == Species.TRex) return false;
        if (one == other) return true;
        if (one == Species.Velociraptor || other == Species.Velociraptor)
            return one == Species.Triceratops || other == Species.Triceratops;

        return true;
    }
}
