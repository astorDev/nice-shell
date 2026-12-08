namespace NiceShell;

public static class ShShim
{
    public static readonly char[] UnsafeCharacters = ['$', '`', '\\', '"', '\'', '\n', '\r'];

    public const string Template = """
#!/bin/sh
exec "{0}" "$@"

""";

    public static readonly UnixFileMode ShimMode =
        UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute |
        UnixFileMode.GroupRead | UnixFileMode.GroupExecute |
        UnixFileMode.OtherRead | UnixFileMode.OtherExecute;

    public static readonly ShimSaver Saver = new(SaveTo, "sh");

    public static string Create(File executableFile)
    {
        var absolutePath = Path.GetFullPath(executableFile.FullPath);
        if (absolutePath.Any(UnsafeCharacters.Contains)) throw new ArgumentException("Executable path contains characters that cannot be safely represented in a shell shim.", nameof(executableFile.FullPath));
        var script = string.Format(Template, absolutePath.Replace('\\', '/'));
        return script.ReplaceLineEndings("\n");
    }

    public static FileSave SaveTo(Folder folder, string alias, File executableFile)
    {
        var content = Create(executableFile);
        var shimFileTarget = folder.File(alias);
        var result = shimFileTarget.SaveContent(content);
        if (!OperatingSystem.IsWindows()) System.IO.File.SetUnixFileMode(shimFileTarget.FullPath, ShimMode);
        return result;
    }
}