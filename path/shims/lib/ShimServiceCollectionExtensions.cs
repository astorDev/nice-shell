using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace NiceShell;

public static class ShimServiceCollectionExtensions
{
    public static IServiceCollection AddShimServiceForCurrentOs(this IServiceCollection services) =>
        services.AddSingleton(provider => new ShimService(provider.GetRequiredService<ILogger<ShimService>>(), OperatingSystem.IsWindows()));
}
