using Xunit;

namespace JurassicCode.Tests;

public class SpeciesTests
{
    [Fact]
    public void A_T_Rex_has_two_names_but_is_one_species() =>
        Assert.Equal(Species.Of("Tyrannosaurus Rex"), Species.Of("T-Rex"));

    [Fact]
    public void Two_species_are_different() =>
        Assert.NotEqual(Species.Of("Velociraptor"), Species.Of("Triceratops"));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void A_species_needs_a_name(string? name) =>
        Assert.Throws<ArgumentException>(() => Species.Of(name!));
}
