using Microsoft.Extensions.Logging;

namespace NiceShell;

public class WindowsUserPathVariable(ILogger<WindowsUserPathVariable> logger) : IUserPathVariableStrategy
{
    public void Ensure(string path)
    {
        var current = Environment.GetEnvironmentVariable("PATH", EnvironmentVariableTarget.User) ?? string.Empty;
        var entries = current.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries);
        var exists = entries.Contains(path, StringComparer.OrdinalIgnoreCase);
        if (!exists) Environment.SetEnvironmentVariable("PATH", AppendPath(current, path), EnvironmentVariableTarget.User);
        logger.LogInformation(exists ? "Checked {Path}; already present in the user PATH environment variable." : "Added {Path} to the user PATH environment variable.", path);
    }

    public void Remove(string path)
    {
        var current = Environment.GetEnvironmentVariable("PATH", EnvironmentVariableTarget.User) ?? string.Empty;
        var updated = RemoveExistingPath(current, path);
        var removed = current != updated;
        if (removed) Environment.SetEnvironmentVariable("PATH", updated, EnvironmentVariableTarget.User);
        logger.LogInformation(removed ? "Removed {Path} from the user PATH environment variable." : "Checked {Path}; it was not present in the user PATH environment variable.", path);
    }

    public static string AppendPath(string current, string path) => string.IsNullOrEmpty(current) ? path : $"{current}{Path.PathSeparator}{path}";

    public static string RemoveExistingPath(string current, string path)
    {
        var entries = current.Split(Path.PathSeparator);
        var remaining = entries.Where(entry => !string.Equals(entry, path, StringComparison.OrdinalIgnoreCase)).ToArray();
        return string.Join(Path.PathSeparator, remaining);
    }
}
