using JurassicCode.Db2;
using Xunit;

namespace JurassicCode.Tests;

public class TracedParkServiceTests
{
    private readonly Database _database = new();
    private readonly List<string> _trace = [];
    private readonly TracedParkService _park;

    public TracedParkServiceTests()
    {
        _park = new TracedParkService(new ParkService(_database), _trace.Add);
        _park.AddZone("Ridge", true);
        _park.AddZone("Valley", false);
        _park.AddDinosaurToZone("Ridge", new Dinosaur { Name = "Blue", Species = "Velociraptor" });
    }

    [Fact]
    public void Moves_the_dinosaur_and_records_it()
    {
        _park.ToggleZone("Valley");

        _park.MoveDinosaur("Ridge", "Valley", "Blue");

        Assert.Equal(["Blue"], _database.Zones["Valley"].DinosaurCodes);
        Assert.Equal(["Blue: Ridge -> Valley"], _trace);
    }

    [Fact]
    public void Does_not_record_a_refused_move()
    {
        Assert.Throws<Exception>(() => _park.MoveDinosaur("Ridge", "Valley", "Blue"));

        Assert.Empty(_trace);
    }
}
