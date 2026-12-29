using JurassicCode.Db2;

namespace JurassicCode;

// Decides who may enter a zone. Occupants already there are left alone.
public class Admission(Database park, Cohabitation cohabitation)
{
    public void Check(string zoneName, string dinosaurName, string species)
    {
        // A closed or unknown zone already has its own error
        if (zoneName is null || park.Zones.GetValueOrDefault(zoneName) is not { AccessStatus: true } zone) return;

        var occupants = zone.DinosaurCodes
            .Where(name => name != dinosaurName)
            .Select(name => Species.Of(Database.Dinosaurs(park)[name].Species));

        if (!cohabitation.IsSafe(Species.Of(species), occupants))
            throw new Exception($"{dinosaurName} ({species}) cannot live with the occupants of {zoneName}.");
    }
}
