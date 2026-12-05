using Copaster;
using Microsoft.Extensions.Logging;
using File = Copaster.File;

namespace NiceShell;

public class ShimService(ILogger<ShimService> logger, bool writesCmdShim)
{
    public IReadOnlyList<File> SaveFiles(Folder targetFolder, File executableFileToShim, string alias)
    {
        var validAlias = alias.EnsureValidAlias();
        var executablePath = executableFileToShim.CheckedFullPath(logger);
        var folder = targetFolder.EnsureExists();
        var shFile = folder.SaveShFile(validAlias, executablePath);
        logger.LogInformation("Saved sh shim `{Path}`", shFile.FullPath);
        if (!writesCmdShim)
        {
            return [shFile];
        }

        var cmdFile = folder.SaveCmdFile(validAlias, executablePath);
        logger.LogInformation("Saved cmd shim `{Path}`", cmdFile.FullPath);
        return [shFile, cmdFile];
    }
}
