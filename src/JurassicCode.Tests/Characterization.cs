using JurassicCode.Db2;
using Xunit;

namespace JurassicCode.Tests;

// What the code does today, surprises included: not what it should do.
// Same class as the existing tests: xunit never runs them at the same time, and they all share one static database.
public partial class ParkServiceTests
{
    private ParkService AnEmptyPark()
    {
        DataAccessLayer.Init(new Database());
        return _parkService;
    }

    private static Dinosaur ADinosaur(string name, string species = "Stegosaurus") => new() { Name = name, Species = species };

    private static string[] NamesIn(ParkService park, string zone) =>
        park.GetAllZones().Single(z => z.Name == zone).Dinosaurs.Select(d => d.Name).ToArray();

    [Fact]
    public void A_zone_only_remembers_the_names_of_its_dinosaurs()
    {
        var park = AnEmptyPark();
        park.AddZone("Paddock 9", true);
        park.AddDinosaurToZone("Paddock 9", new Dinosaur { Name = "Cera", Species = "Triceratops", IsCarnivorous = false, IsSick = true });

        var cera = park.GetDinosaursInZone("Paddock 9").Single();

        Assert.Equal("Cera", cera.Name);
        Assert.Null(cera.Species);
        Assert.True(cera.IsCarnivorous);
        Assert.False(cera.IsSick);
    }

    [Fact]
    public void The_whole_park_remembers_everything()
    {
        var park = AnEmptyPark();
        park.AddZone("Paddock 9", true);
        park.AddDinosaurToZone("Paddock 9", new Dinosaur { Name = "Cera", Species = "Triceratops", IsCarnivorous = false, IsSick = true });

        var cera = park.GetAllZones().Single().Dinosaurs.Single();

        Assert.Equal("Triceratops", cera.Species);
        Assert.False(cera.IsCarnivorous);
        Assert.True(cera.IsSick);
    }

    [Fact]
    public void Moving_an_unknown_dinosaur_succeeds_and_does_nothing()
    {
        var park = AnEmptyPark();
        park.AddZone("A", true);
        park.AddZone("B", true);

        park.MoveDinosaur("A", "B", "Nobody");

        Assert.Empty(NamesIn(park, "A"));
        Assert.Empty(NamesIn(park, "B"));
    }

    [Fact]
    public void A_dinosaur_can_leave_a_closed_zone()
    {
        var park = AnEmptyPark();
        park.AddZone("A", true);
        park.AddZone("B", true);
        park.AddDinosaurToZone("A", ADinosaur("Stego"));
        park.ToggleZone("A");

        park.MoveDinosaur("A", "B", "Stego");

        Assert.Empty(NamesIn(park, "A"));
        Assert.Equal(["Stego"], NamesIn(park, "B"));
    }

    [Fact]
    public void A_dinosaur_cannot_enter_a_closed_zone()
    {
        var park = AnEmptyPark();
        park.AddZone("A", true);
        park.AddZone("B", false);
        park.AddDinosaurToZone("A", ADinosaur("Stego"));

        var error = Assert.Throws<Exception>(() => park.MoveDinosaur("A", "B", "Stego"));

        Assert.Equal("Zones are closed or do not exist.", error.Message);
        Assert.Equal(["Stego"], NamesIn(park, "A"));
    }

    [Fact]
    public void Two_dinosaurs_cannot_share_a_name_even_in_different_zones()
    {
        var park = AnEmptyPark();
        park.AddZone("A", true);
        park.AddZone("B", true);
        park.AddDinosaurToZone("A", ADinosaur("Blue"));

        Assert.Throws<ArgumentException>(() => park.AddDinosaurToZone("B", ADinosaur("Blue")));
        Assert.Empty(NamesIn(park, "B"));
    }

    [Fact]
    public void Two_zones_cannot_share_a_name()
    {
        var park = AnEmptyPark();
        park.AddZone("A", true);

        Assert.Equal("Zone already exists.", Assert.Throws<Exception>(() => park.AddZone("A", false)).Message);
    }

    [Fact]
    public void Toggling_an_unknown_zone_is_silently_ignored() => AnEmptyPark().ToggleZone("Nowhere");

    [Fact]
    public void An_unknown_zone_only_fails_when_its_dinosaurs_are_read()
    {
        var dinosaurs = AnEmptyPark().GetDinosaursInZone("Nowhere");

        Assert.Equal("Zone does not exist.", Assert.Throws<Exception>(() => dinosaurs.ToList()).Message);
    }

    [Theory]
    [InlineData("T-Rex", "Triceratops", false)]
    [InlineData("Tyrannosaurus Rex", "Triceratops", true)] // same animal, other answer
    [InlineData("Velociraptor", "Velociraptor", false)]
    [InlineData("Velociraptor", "Triceratops", true)]
    [InlineData("Velociraptor", "Stegosaurus", false)]
    [InlineData("Stegosaurus", "Allosaurus", true)]
    public void Coexistence_depends_on_the_exact_name_of_the_species(string one, string other, bool expected)
    {
        Assert.Equal(expected, _parkService.CanSpeciesCoexist(one, other));
        Assert.Equal(expected, _parkService.CanSpeciesCoexist(other, one));
    }

    [Fact]
    public void The_park_opens_with_a_forbidden_cohabitation()
    {
        var species = new ParkService().GetAllZones().Single(z => z.Name == "Ismaloya Mountains").Dinosaurs.Select(d => d.Species).ToArray();

        Assert.Contains("T-Rex", species);
        Assert.Contains("Triceratops", species);
    }
}
