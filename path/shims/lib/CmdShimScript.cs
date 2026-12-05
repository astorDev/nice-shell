namespace NiceShell;

public static class CmdShimScript
{
    public static string Render(string executablePath) =>
        string.Join("\r\n", "@echo off", $"call \"{executablePath.EnsureNoCharsOf("%")}\" %*", "exit /b %ERRORLEVEL%", string.Empty);
}
