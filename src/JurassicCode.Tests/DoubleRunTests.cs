using JurassicCode.Db2;
using Xunit;
using Xunit.Abstractions;

namespace JurassicCode.Tests;

// Two copies of the same park, the same moves: a dinosaur cannot be moved twice in one park.
public class DoubleRunTests(ITestOutputHelper output)
{
    private const int Seed = 1993;
    private static readonly string[] Zones = ["Ridge", "Valley", "River", "Meadow", "Lab", "Nowhere"];

    [Fact]
    public void Both_versions_move_dinosaurs_the_same_way()
    {
        var random = new Random(Seed);
        var (moved, refused, ignored) = (0, 0, 0);
        var (before, after) = (APark(), APark());

        for (var i = 0; i < 1000; i++)
        {
            // The rule freezes a park after a while: start again with two new ones
            if (i % 20 == 0) (before, after) = (APark(), APark());
            var legacy = new ParkService(before);
            var candidate = new Relocation(after, new Admission(after, new Cohabitation()));
            var (dinosaur, from, to) = ARandomMove(random, before);
            var previous = State(before);

            var expected = Outcome(() => legacy.MoveDinosaur(from, to, dinosaur));

            Assert.Equal(expected, Outcome(() => candidate.Move(dinosaur, from, to)));
            Assert.Equal(State(before), State(after));

            if (expected != "ok") refused++;
            else if (previous == State(before)) ignored++;
            else moved++;
        }

        output.WriteLine($"moved {moved}, refused {refused}, ignored {ignored}");
        // No difference proves nothing if nothing moves
        Assert.True(moved >= 200, $"Only {moved} dinosaurs really moved.");
        Assert.True(refused >= 50, $"Only {refused} moves were refused.");
        Assert.True(ignored >= 20, $"Only {ignored} moves were ignored.");
    }

    // Four times out of five, starts from the zone where the dinosaur really is
    private static (string Dinosaur, string From, string To) ARandomMove(Random random, Database park)
    {
        var dinosaur = "D" + random.Next(14); // D12 and D13 do not exist
        var home = park.Zones.FirstOrDefault(z => z.Value.DinosaurCodes.Contains(dinosaur)).Key;
        var from = home is not null && random.Next(5) > 0 ? home : Zones[random.Next(Zones.Length)];

        return (dinosaur, from, Zones[random.Next(Zones.Length)]);
    }

    private static Database APark()
    {
        var database = new Database();
        var park = new ParkService(database);
        foreach (var zone in Zones.SkipLast(1)) park.AddZone(zone, true);
        for (var i = 0; i < 12; i++)
            park.Restore(Zones[i % 4], new Dinosaur { Name = "D" + i, Species = SpeciesOf(i) });
        park.ToggleZone("Lab");

        return database;
    }

    private static string SpeciesOf(int i) => i switch
    {
        11 => "Tyrannosaurus Rex",
        10 => "Velociraptor",
        _ => i % 2 == 0 ? "Stegosaurus" : "Triceratops"
    };

    private static string Outcome(Action action)
    {
        try { action(); return "ok"; }
        catch (Exception e) { return e.Message; }
    }

    private static string State(Database park) =>
        string.Join(" ", park.Zones.Select(z => $"{z.Key}:{string.Join(",", z.Value.DinosaurCodes)}"));
}
