using Microsoft.Extensions.Logging;

namespace NiceShell;

public class UnixUserPathProfile(Copaster.File profileFile, ILogger logger) : IUserPathVariableStrategy
{
    public void Ensure(string path)
    {
        var pathEntry = PathEntry.Validated(path);
        if (IsOnCurrentPath(pathEntry.Path))
        {
            logger.LogInformation("Checked {Path}; already present in the current PATH.", pathEntry.Path);
            return;
        }
        EnsurePathEntryAdded(pathEntry);
    }

    public void Remove(string path)
    {
        var pathEntry = PathEntry.Validated(path);
        RemovePathEntry(pathEntry);
    }

    public static UnixUserPathProfile ForCurrentShell(ILogger logger)
    {
        var homeFolder = EnsureHomeFolder();
        var profileName = ProfileNameForCurrentShell();
        var profileFile = homeFolder.File(profileName);
        if (!profileFile.Exists) logger.LogInformation("Creating user PATH profile at {Profile}.", profileFile.Path);
        profileFile.EnsureExists();
        return new UnixUserPathProfile(profileFile, logger);
    }

    public static Copaster.Folder EnsureHomeFolder()
    {
        var homePath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var homeFolder = new Copaster.Folder(homePath);
        return homeFolder.EnsureExists();
    }

    public static string ProfileNameForCurrentShell()
    {
        var shell = Environment.GetEnvironmentVariable("SHELL") ?? string.Empty;
        var shellName = System.IO.Path.GetFileName(shell);
        return shellName switch
        {
            "zsh" => ".zprofile",
            "bash" => ".bash_profile",
            _ => ".profile"
        };
    }

    public void EnsurePathEntryAdded(PathEntry pathEntry)
    {
        System.IO.File.AppendAllText(profileFile.Path, $"{Environment.NewLine}{pathEntry.ExportLine}{Environment.NewLine}");
        logger.LogInformation("Added {Path} to {Profile}.", pathEntry.Path, profileFile.Path);
    }

    public static bool IsOnCurrentPath(string path)
    {
        var currentPath = Environment.GetEnvironmentVariable("PATH") ?? string.Empty;
        var entries = currentPath.Split(System.IO.Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries);
        return entries.Contains(path, StringComparer.Ordinal);
    }

    public void RemovePathEntry(PathEntry pathEntry)
    {
        if (!profileFile.Content.Contains(pathEntry.ExportLine, StringComparison.Ordinal))
        {
            logger.LogInformation("Checked {Path}; no managed entry was present in {Profile}.", pathEntry.Path, profileFile.Path);
            return;
        }
        profileFile.Replace(pathEntry.ExportLine, string.Empty);
        logger.LogInformation("Removed {Path} from {Profile}.", pathEntry.Path, profileFile.Path);
    }
}
