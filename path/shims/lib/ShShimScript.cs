namespace NiceShell;

public static class ShShimScript
{
    private const string ForbiddenChars = "$`\\\"'\n\r";

    public static string Render(string executablePath) =>
        string.Join('\n', "#!/bin/sh", $"exec \"{executablePath.ToShellPath()}\" \"$@\"", string.Empty);

    public static string ToShellPath(this string executablePath) =>
        (OperatingSystem.IsWindows() ? executablePath.Replace('\\', '/') : executablePath)
            .EnsureNoCharsOf(ForbiddenChars);
}
