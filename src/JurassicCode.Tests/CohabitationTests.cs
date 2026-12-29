using Xunit;

namespace JurassicCode.Tests;

public class CohabitationTests
{
    [Fact]
    public void Everyone_is_safe_in_an_empty_zone() => Assert.True(IsSafe("T-Rex"));

    [Theory]
    [InlineData("T-Rex", "Triceratops", false)]
    [InlineData("Tyrannosaurus Rex", "Triceratops", false)]
    [InlineData("T-Rex", "T-Rex", false)]
    [InlineData("Velociraptor", "Velociraptor", true)] // they live in packs
    [InlineData("Velociraptor", "Triceratops", true)]
    [InlineData("Velociraptor", "Stegosaurus", false)]
    [InlineData("Stegosaurus", "Allosaurus", true)]
    public void Depends_on_both_species(string one, string other, bool expected)
    {
        Assert.Equal(expected, IsSafe(one, other));
        Assert.Equal(expected, IsSafe(other, one));
    }

    [Fact]
    public void One_dangerous_occupant_is_enough() =>
        Assert.False(IsSafe("Velociraptor", "Triceratops", "Velociraptor", "Stegosaurus"));

    private static bool IsSafe(string newcomer, params string[] occupants) =>
        new Cohabitation().IsSafe(Species.Of(newcomer), occupants.Select(Species.Of));
}
