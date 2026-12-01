namespace NiceShell;

public abstract class ShimGenerator(Copaster.Folder folder)
{
    public Copaster.Folder Folder { get; } = folder;

    public static ShimGenerator ForCurrentOs(Copaster.Folder folder)
    {
        var existingFolder = folder.EnsureExists();
        return OperatingSystem.IsWindows() ? new WindowsShimGenerator(existingFolder) : new UnixShimGenerator(existingFolder);
    }

    public abstract void Generate(string name, string executable);
}

[System.Runtime.Versioning.UnsupportedOSPlatform("windows")]
public class UnixShimGenerator(Copaster.Folder folder) : ShimGenerator(folder)
{
    public static readonly UnixFileMode ExecutableFileMode = UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute | UnixFileMode.GroupRead | UnixFileMode.GroupExecute | UnixFileMode.OtherRead | UnixFileMode.OtherExecute;

    public override void Generate(string name, string executable)
    {
        var file = Folder.File(name);
        var quotedExecutable = "'" + executable.Replace("'", "'\\''") + "'";
        var content = $"#!/bin/sh\nexec {quotedExecutable} \"$@\"\n";
        System.IO.File.WriteAllText(file.Path, content);
        File.SetUnixFileMode(file.Path, ExecutableFileMode);
    }
}

public class WindowsShimGenerator(Copaster.Folder folder) : ShimGenerator(folder)
{
    public override void Generate(string name, string executable)
    {
        var file = Folder.File(name + ".cmd");
        var content = $"@echo off\r\n\"{executable}\" %*\r\n";
        System.IO.File.WriteAllText(file.Path, content);
    }
}
