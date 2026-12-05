namespace NiceShell;

public static class ShShimScript
{
    public static readonly char[] UnsafeCharacters = ['$', '`', '\\', '"', '\'', '\n', '\r'];

    public const string Template = """
#!/bin/sh
exec "{0}" "$@"

""";

    public static string Create(string executablePath)
    {
        var absolutePath = Path.GetFullPath(executablePath);
        if (absolutePath.Any(UnsafeCharacters.Contains)) throw new ArgumentException("Executable path contains characters that cannot be safely represented in a shell shim.", nameof(executablePath));
        var script = string.Format(Template, absolutePath.Replace('\\', '/'));
        return script.ReplaceLineEndings("\n");
    }
}
