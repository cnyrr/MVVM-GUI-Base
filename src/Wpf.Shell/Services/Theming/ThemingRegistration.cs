using Microsoft.Extensions.DependencyInjection;
using Wpf.Shell.Services.Theming.Contracts;
using Wpf.Shell.Services.Theming.Internal;

namespace Wpf.Shell.Services.Theming
{
    internal static class ThemingRegistration
    {
        public static IServiceCollection AddTheming(this IServiceCollection services)
        {
            services.AddSingleton<ITheming, ThemingService>();
            return services;
        }
    }
}
