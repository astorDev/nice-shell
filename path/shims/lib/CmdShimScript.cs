namespace NiceShell;

public static class CmdShimScript
{
    public static string Create(string executablePath)
    {
        var absolutePath = Path.GetFullPath(executablePath);
        if (absolutePath.Contains('%')) throw new ArgumentException("Executable path contains '%' which cannot be safely represented in a command shim.", nameof(executablePath));
        var script = $"@echo off\ncall \"{absolutePath}\" %*\nexit /b %ERRORLEVEL%\n";
        return script.ReplaceLineEndings("\r\n");
    }
}
