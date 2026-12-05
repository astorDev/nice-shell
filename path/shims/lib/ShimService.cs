using Microsoft.Extensions.Logging;

namespace NiceShell;

public class ShimService(ILogger<ShimService> logger)
{
    public const string AliasPattern = "^[A-Za-z0-9_.-]+$";

    public const string CmdExtension = ".cmd";

    public static readonly UnixFileMode ShimMode =
        UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute |
        UnixFileMode.GroupRead | UnixFileMode.GroupExecute |
        UnixFileMode.OtherRead | UnixFileMode.OtherExecute;

    public IReadOnlyList<Copaster.File> SaveFiles(Copaster.Folder targetFolder, Copaster.File executableFileToShim, string alias)
    {
        if (!System.Text.RegularExpressions.Regex.IsMatch(alias, AliasPattern)) throw new ArgumentException("Alias must contain only letters, digits, underscore, period, or hyphen.", nameof(alias));
        var executablePath = Path.GetFullPath(executableFileToShim.Path);
        ShShimScript.Create(executablePath);
        if (OperatingSystem.IsWindows()) CmdShimScript.Create(executablePath);
        if (!System.IO.File.Exists(executablePath)) logger.LogWarning("Executable {Executable} does not exist; creating shims anyway.", executablePath);
        targetFolder.EnsureExists();
        return OperatingSystem.IsWindows() ? SaveWindows(targetFolder, alias, executablePath) : SaveUnix(targetFolder, alias, executablePath);
    }

    public IReadOnlyList<Copaster.File> SaveUnix(Copaster.Folder folder, string alias, string executablePath)
    {
        var shim = folder.File(alias);
        System.IO.File.WriteAllText(shim.Path, ShShimScript.Create(executablePath));
        if (!OperatingSystem.IsWindows()) System.IO.File.SetUnixFileMode(shim.Path, ShimMode);
        logger.LogInformation("Created sh shim {ShimPath}", Path.GetFullPath(shim.Path));
        return new[] { shim };
    }

    public IReadOnlyList<Copaster.File> SaveWindows(Copaster.Folder folder, string alias, string executablePath)
    {
        var shShim = folder.File(alias);
        var cmdShim = folder.File($"{alias}{CmdExtension}");
        System.IO.File.WriteAllText(shShim.Path, ShShimScript.Create(executablePath));
        System.IO.File.WriteAllText(cmdShim.Path, CmdShimScript.Create(executablePath));
        logger.LogInformation("Created sh shim {ShimPath}", Path.GetFullPath(shShim.Path));
        logger.LogInformation("Updated cmd shim {ShimPath}", Path.GetFullPath(cmdShim.Path));
        return new[] { shShim, cmdShim };
    }
}
