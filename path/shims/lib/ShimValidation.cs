using System.Text.RegularExpressions;
using Copaster;
using Microsoft.Extensions.Logging;
using File = Copaster.File;

namespace NiceShell;

public static class ShimValidation
{
    private static readonly Regex AliasPattern = new("^[A-Za-z0-9_.-]+$");

    public static string EnsureValidAlias(this string alias) =>
        AliasPattern.IsMatch(alias)
            ? alias
            : throw new ArgumentException($"Alias `{alias}` must match ^[A-Za-z0-9_.-]+$.", nameof(alias));

    public static string EnsureNoCharsOf(this string path, string forbidden) =>
        path.IndexOfAny(forbidden.ToCharArray()) < 0
            ? path
            : throw new ArgumentException($"Path `{path}` must not contain any of `{forbidden}`.", nameof(path));

    public static string CheckedFullPath(this File executable, ILogger logger)
    {
        if (!executable.Exists)
        {
            logger.LogWarning("Executable `{Path}` does not exist. Writing the shim anyway.", executable.FullPath);
        }

        return executable.FullPath;
    }
}
