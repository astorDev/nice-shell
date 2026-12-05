namespace NiceShell;

public static class ShShimScript
{
    public static string Create(string executablePath)
    {
        var absolutePath = Path.GetFullPath(executablePath);
        var unsafeCharacters = new[] { '$', '`', '\\', '"', '\'', '\n', '\r' };
        if (absolutePath.Any(unsafeCharacters.Contains)) throw new ArgumentException("Executable path contains characters that cannot be safely represented in a shell shim.", nameof(executablePath));
        var script = $"#!/bin/sh\nexec \"{absolutePath.Replace('\\', '/')}\" \"$@\"\n";
        return script.ReplaceLineEndings("\n");
    }
}
