using JurassicCode.Db2;
using Xunit;

namespace JurassicCode.Tests;

public class RelocationTests
{
    private readonly Database _database = new();
    private readonly Relocation _relocation;

    public RelocationTests()
    {
        var park = new ParkService(_database);
        park.AddZone("Ridge", true);
        park.AddZone("Valley", true);
        park.AddZone("Lab", false);
        park.AddDinosaurToZone("Ridge", new Dinosaur { Name = "Ducky", Species = "Triceratops" });
        park.AddDinosaurToZone("Valley", new Dinosaur { Name = "Rex", Species = "T-Rex" });
        _relocation = new Relocation(_database, new Admission(_database, new Cohabitation()));
    }

    [Fact]
    public void Moves_a_dinosaur_to_an_empty_open_zone()
    {
        _database.Zones["Lab"].AccessStatus = true;

        _relocation.Move("Ducky", "Ridge", "Lab");

        Assert.Equal("Ridge: | Valley: Rex | Lab: Ducky", State());
    }

    [Theory]
    [InlineData("Ridge", "Lab")]
    [InlineData("Ridge", "Nowhere")]
    [InlineData("Nowhere", "Ridge")]
    [InlineData(null, "Ridge")]
    public void Refuses_a_closed_or_unknown_zone(string? from, string to)
    {
        var error = Assert.Throws<Exception>(() => _relocation.Move("Ducky", from!, to));

        Assert.Equal("Zones are closed or do not exist.", error.Message);
        Assert.Equal("Ridge: Ducky | Valley: Rex | Lab:", State());
    }

    [Fact]
    public void Refuses_a_dangerous_cohabitation()
    {
        Assert.Throws<Exception>(() => _relocation.Move("Ducky", "Ridge", "Valley"));

        Assert.Equal("Ridge: Ducky | Valley: Rex | Lab:", State());
    }

    [Fact]
    public void Refuses_an_unknown_dinosaur()
    {
        var error = Assert.Throws<Exception>(() => _relocation.Move("Nobody", "Ridge", "Valley"));

        Assert.Equal("Nobody is not in Ridge.", error.Message);
        Assert.Equal("Ridge: Ducky | Valley: Rex | Lab:", State());
    }

    private string State() =>
        string.Join(" | ", _database.Zones.Select(z => $"{z.Key}: {string.Join(",", z.Value.DinosaurCodes)}".TrimEnd()));
}
