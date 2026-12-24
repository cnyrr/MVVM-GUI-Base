using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.DependencyInjection;

namespace Wpf.Shell.Services
{
    internal sealed class ViewModelFactory : IViewModelFactory
    {
        private readonly IServiceProvider _provider;

        public ViewModelFactory(IServiceProvider provider)
        {
            _provider = provider;
        }

        public TViewModel Create<TViewModel>() where TViewModel : ObservableObject
            => _provider.GetRequiredService<TViewModel>();
    }
}
