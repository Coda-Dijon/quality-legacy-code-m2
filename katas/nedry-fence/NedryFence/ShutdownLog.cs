namespace NedryFence;

public class ShutdownLog
{
    private readonly List<string> _entries = [];

    public IReadOnlyList<string> Entries => _entries;

    public void Record(string fenceName, string operatorName, DateTime at) =>
        _entries.Add($"{at:yyyy-MM-dd HH:mm} {operatorName} shut down {fenceName}");
}
