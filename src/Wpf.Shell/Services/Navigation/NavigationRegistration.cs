using Microsoft.Extensions.DependencyInjection;
using Wpf.Shell.Services.Navigation.Contracts;
using Wpf.Shell.Services.Navigation.Internal;

namespace Wpf.Shell.Services.Navigation
{
    /// <summary>
    /// DI registration for navigation. <see cref="Wpf.Shell.ShellBuilder"/> calls
    /// <see cref="AddNavigation"/> once to register the navigation service, the facade, and the
    /// ViewModel factory. Tab roots are registered by the builder itself.
    /// </summary>
    internal static class NavigationRegistration
    {
        /// <summary>
        /// Registers navigation's core services as singletons.
        /// </summary>
        public static IServiceCollection AddNavigation(this IServiceCollection services)
        {
            services.AddSingleton<IViewModelFactory, ViewModelFactory>();
            services.AddSingleton<INavigationService, NavigationService>();
            services.AddSingleton<INavigationFacade, NavigationFacade>();
            return services;
        }
    }
}
