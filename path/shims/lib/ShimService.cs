using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;

namespace NiceShell;

public partial class ShimService(ILogger<ShimService> logger, bool includeCmd)
{
    [GeneratedRegex("^[A-Za-z0-9_.-]+$")]
    public static partial Regex AliasPattern();

    public IReadOnlyList<Copaster.File> SaveFiles(Copaster.Folder targetFolder, Copaster.File executableFileToShim, string alias)
    {
        if (!AliasPattern().IsMatch(alias)) throw new ArgumentException($"Invalid alias `{alias}`.", nameof(alias));
        var executable = executableFileToShim.FullPath;
        if (!executableFileToShim.Exists) logger.LogWarning("Executable `{Path}` does not exist. Writing shim anyway.", executable);
        targetFolder.EnsureExists();
        return Write(targetFolder, alias, executable);
    }

    public List<Copaster.File> Write(Copaster.Folder folder, string alias, string executable)
    {
        var shFile = folder.File(alias);
        var shim = ShShimScript.Render(executable).ReplaceLineEndings("\n");
        var files = new List<Copaster.File> { shFile.WriteShim("sh", shim, logger) };
        if (includeCmd) files.Add(folder.File($"{alias}.cmd").WriteShim("cmd", CmdShimScript.Render(executable), logger));
        return files;
    }
}
