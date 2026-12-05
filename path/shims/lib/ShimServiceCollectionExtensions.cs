using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace NiceShell;

public static class ShimServiceCollectionExtensions
{
    public static IServiceCollection AddShimServiceForCurrentOs(this IServiceCollection services) =>
        services.AddSingleton(CreateShimService);

    public static ShimService CreateShimService(IServiceProvider provider) =>
        new(provider.GetRequiredService<ILogger<ShimService>>(), OperatingSystem.IsWindows());
}
