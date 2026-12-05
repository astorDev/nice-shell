namespace NiceShell;

public static class CmdShimScript
{
    public const char UnsafeCharacter = '%';

    public const string Template = """
@echo off
call "{0}" %*
exit /b %ERRORLEVEL%

""";

    public static string Create(string executablePath)
    {
        var absolutePath = Path.GetFullPath(executablePath);
        if (absolutePath.Contains(UnsafeCharacter)) throw new ArgumentException("Executable path contains '%' which cannot be safely represented in a command shim.", nameof(executablePath));
        var script = string.Format(Template, absolutePath);
        return script.ReplaceLineEndings("\r\n");
    }
}
