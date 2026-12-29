namespace JurassicCode;

// A decorator: traces every move without touching MoveDinosaur
public class TracedParkService(IParkService park, Action<string> trace) : IParkService
{
    public void MoveDinosaur(string fromZoneName, string toZoneName, string dinosaurName)
    {
        park.MoveDinosaur(fromZoneName, toZoneName, dinosaurName);
        trace($"{dinosaurName}: {fromZoneName} -> {toZoneName}");
    }

    public void AddZone(string name, bool isOpen) => park.AddZone(name, isOpen);
    public void AddDinosaurToZone(string zoneName, Dinosaur dinosaur) => park.AddDinosaurToZone(zoneName, dinosaur);
    public void ToggleZone(string zoneName) => park.ToggleZone(zoneName);
    public bool CanSpeciesCoexist(string species1, string species2) => park.CanSpeciesCoexist(species1, species2);
    public IEnumerable<Dinosaur> GetDinosaursInZone(string zoneName) => park.GetDinosaursInZone(zoneName);
    public IEnumerable<Zone> GetAllZones() => park.GetAllZones();
}
