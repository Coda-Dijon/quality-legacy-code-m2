using JurassicCode.Db2;
using Xunit;

namespace JurassicCode.Tests;

// Same class as the other test that opens the static park: xunit never runs them at the same time.
// The answers live in the .verified.txt files: read them before you approve them
public partial class CharacterizationTests
{
    [Fact]
    public Task The_whole_park_on_opening_day()
    {
        DataAccessLayer.Init(new Database());

        return Verify(new ParkService().GetAllZones())
            .ScrubMember("LastFed"); // DateTime.Now: changes at every run
    }

    [Fact]
    public Task The_dinosaurs_of_a_zone()
    {
        var park = AnEmptyPark();
        park.AddZone("Paddock 9", true);
        park.AddDinosaurToZone("Paddock 9", new Dinosaur { Name = "Cera", Species = "Triceratops", IsCarnivorous = false, IsSick = true });

        // Known bug, approved as it is: no species, wrong diet, wrong health
        return Verify(park.GetDinosaursInZone("Paddock 9"));
    }
}
