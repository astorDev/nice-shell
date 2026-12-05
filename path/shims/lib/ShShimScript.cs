namespace NiceShell;

public static class ShShimScript
{
    public const string ForbiddenCharacters = "$`\\\"'\r\n";

    public static readonly UnixFileMode Mode =
        UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute |
        UnixFileMode.GroupRead | UnixFileMode.GroupExecute |
        UnixFileMode.OtherRead | UnixFileMode.OtherExecute;

    public static string ToShellPath(string path) =>
        OperatingSystem.IsWindows() ? path.Replace('\\', '/') : path;

    public static string Render(string executablePath)
    {
        var path = ToShellPath(executablePath);
        var invalid = path.IndexOfAny(ForbiddenCharacters.ToCharArray()) >= 0;
        return invalid
            ? throw new ArgumentException($"Path `{path}` contains shell-special characters.")
            : $"#!/bin/sh\nexec \"{path}\" \"$@\"\n";
    }
}
