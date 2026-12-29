using JurassicCode.Db2;
using Xunit;

namespace JurassicCode.Tests;

public class AdmissionTests
{
    private readonly Database _database = new();
    private readonly ParkService _park;

    public AdmissionTests()
    {
        _park = new ParkService(_database);
        _park.AddZone("Ridge", true);
        _park.AddZone("Valley", true);
        _park.AddDinosaurToZone("Ridge", ADinosaur("Ducky", "Triceratops"));
    }

    [Fact]
    public void Refuses_to_add_a_dangerous_dinosaur()
    {
        var error = Assert.Throws<Exception>(() => _park.AddDinosaurToZone("Ridge", ADinosaur("Rex", "Tyrannosaurus Rex")));

        Assert.Equal("Rex (Tyrannosaurus Rex) cannot live with the occupants of Ridge.", error.Message);
        Assert.Equal(["Ducky"], _database.Zones["Ridge"].DinosaurCodes);
    }

    [Fact]
    public void Refuses_to_move_a_dangerous_dinosaur_and_leaves_it_where_it_was()
    {
        _park.AddDinosaurToZone("Valley", ADinosaur("Rex", "T-Rex"));

        Assert.Throws<Exception>(() => _park.MoveDinosaur("Valley", "Ridge", "Rex"));

        Assert.Equal(["Rex"], _database.Zones["Valley"].DinosaurCodes);
        Assert.Equal(["Ducky"], _database.Zones["Ridge"].DinosaurCodes);
    }

    [Fact]
    public void Accepts_a_safe_move()
    {
        _park.AddDinosaurToZone("Valley", ADinosaur("Blue", "Velociraptor"));

        _park.MoveDinosaur("Valley", "Ridge", "Blue");

        Assert.Equal(["Ducky", "Blue"], _database.Zones["Ridge"].DinosaurCodes);
    }

    [Fact]
    public void A_dinosaur_is_never_a_danger_to_itself()
    {
        _park.AddDinosaurToZone("Valley", ADinosaur("Rex", "T-Rex"));

        _park.MoveDinosaur("Valley", "Valley", "Rex");

        Assert.Equal(["Rex"], _database.Zones["Valley"].DinosaurCodes);
    }

    [Fact]
    public void Leaves_the_historical_occupants_alone()
    {
        _park.Restore("Ridge", ADinosaur("Rexy", "T-Rex"));

        Assert.Equal(["Ducky", "Rexy"], _database.Zones["Ridge"].DinosaurCodes);
    }

    private static Dinosaur ADinosaur(string name, string species) => new() { Name = name, Species = species };
}
