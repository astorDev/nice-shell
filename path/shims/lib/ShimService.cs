global using Copaster;
global using File = Copaster.File;
using System.Text.RegularExpressions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace NiceShell;

public class ShimService(ILogger<ShimService> logger, IEnumerable<ShimSaver> savers)
{
    public static readonly string AliasPattern = @"^[\w.-]+$";

    public static ShimService ForCurrentOs(ILogger<ShimService> logger) => new(
        logger,
        OperatingSystem.IsWindows() ? [ ShShim.Saver, CmdShim.Saver ] : [ ShShim.Saver ]
    );

    public IReadOnlyList<File> SaveFiles(Folder targetFolder, File executableFileToShim, string alias)
    {
        if (!Regex.IsMatch(alias, AliasPattern)) throw new ArgumentException("Alias must contain only letters, digits, underscore, period, or hyphen.", nameof(alias));
        if (!executableFileToShim.Exists) logger.LogWarning("Executable {Executable} does not exist; creating shims anyway.", executableFileToShim.FullPath);

        targetFolder.EnsureExists();

        return savers.Select(saver => {
            var save = saver.Save(targetFolder, alias, executableFileToShim);
            logger.LogInformation("{Action} {type} shim '{File}'", save.SaveType,  saver.Type, save.File.FullPath);
            return save.File;
        }).ToArray();
    }
}

public record ShimSaver(
    Func<Folder, string, File, FileSave> Save,
    string Type
);

public static class ShimServiceCollectionExtensions
{
    public static IServiceCollection AddShimServiceForCurrentOs(this IServiceCollection services)
    {
        return services.AddSingleton((sp) =>
        {
            var logger = sp.GetRequiredService<ILogger<ShimService>>();
            return ShimService.ForCurrentOs(logger);
        });
    }
}