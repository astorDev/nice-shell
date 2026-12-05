using Microsoft.Extensions.DependencyInjection;

namespace NiceShell;

public static class ShimServiceCollectionExtensions
{
    public static IServiceCollection AddShimServiceForCurrentOs(this IServiceCollection services)
    {
        return services.AddSingleton<ShimService>();
    }
}
