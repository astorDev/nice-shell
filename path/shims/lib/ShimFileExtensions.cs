using Microsoft.Extensions.Logging;

namespace NiceShell;

public static class ShimFileExtensions
{
    public static Copaster.File WriteShim(this Copaster.File file, string kind, string content, ILogger logger)
    {
        var verb = file.Exists ? "Updated" : "Created";
        System.IO.File.WriteAllText(file.FullPath, content);
        if (!OperatingSystem.IsWindows() && kind == "sh") System.IO.File.SetUnixFileMode(file.FullPath, ShShimScript.Mode);
        logger.LogInformation("{Verb} {Kind} shim `{Path}`", verb, kind, file.FullPath);
        return file;
    }
}
