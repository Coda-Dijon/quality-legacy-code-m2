using JurassicCode.Db2;

namespace JurassicCode;

public class Relocation(Database park, Admission admission)
{
    public void Move(string dinosaur, string from, string to)
    {
        var origin = ZoneNamed(from);
        var destination = ZoneNamed(to);

        if (origin is null || destination is not { AccessStatus: true })
            throw new Exception("Zones are closed or do not exist.");
        if (!origin.DinosaurCodes.Contains(dinosaur))
            return; // known bug, kept during the migration: the caller believes it moved

        admission.Check(to, dinosaur, Database.Dinosaurs(park)[dinosaur].Species);
        origin.DinosaurCodes.Remove(dinosaur);
        destination.DinosaurCodes.Add(dinosaur);
    }

    private Entities.ZoneEntity? ZoneNamed(string? name) => name is null ? null : park.Zones.GetValueOrDefault(name);
}
