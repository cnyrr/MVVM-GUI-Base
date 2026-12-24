using Microsoft.Extensions.DependencyInjection;
using Wpf.Shell.Services.Toasts.Contracts;
using Wpf.Shell.Services.Toasts.Internal;
using Wpf.Shell.ViewModels.Toasts;

namespace Wpf.Shell.Services.Toasts
{
    internal static class ToastsRegistration
    {
        public static IServiceCollection AddToasts(this IServiceCollection services)
        {
            services.AddSingleton<ToastHostViewModel>();
            services.AddSingleton<IToastService, ToastService>();
            return services;
        }
    }
}
