namespace JurassicCode;

public record Species
{
    public static readonly Species TRex = new("Tyrannosaurus Rex");
    public static readonly Species Velociraptor = new("Velociraptor");
    public static readonly Species Triceratops = new("Triceratops");

    public string Name { get; }

    private Species(string name) => Name = name;

    public static Species Of(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("A species needs a name.");

        return name == "T-Rex" ? TRex : new Species(name);
    }
}
