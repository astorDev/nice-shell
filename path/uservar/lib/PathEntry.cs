namespace NiceShell;

public sealed class PathEntry
{
    private PathEntry(string path)
    {
        Path = path;
        ExportLine = $"export PATH=\"$PATH:\"{QuoteShellPath(path)}";
    }

    public string Path { get; }

    public string ExportLine { get; }

    public static PathEntry Validated(string path) => new(path);

    public static string QuoteShellPath(string path) => $"'{path.Replace("'", "'\\''")}'";
}
