namespace NiceShell;

public static class CmdShimScript
{
    public static string Render(string executablePath) =>
        executablePath.Contains('%')
            ? throw new ArgumentException($"Path `{executablePath}` contains `%`.")
            : $"@echo off\ncall \"{executablePath}\" %*\nexit /b %ERRORLEVEL%\n".ReplaceLineEndings("\r\n");
}
