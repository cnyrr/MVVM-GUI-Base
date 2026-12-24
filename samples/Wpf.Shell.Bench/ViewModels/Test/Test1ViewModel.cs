using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using Wpf.Shell.Services.Navigation.Contracts;
using Wpf.Shell.ViewModels;

namespace Wpf.Shell.Bench.ViewModels.Test
{
    public sealed partial class Test1ViewModel
        : ViewModelBase,
          INavigationAware
    {
        private readonly INavigationFacade _nav;

        public Test1ViewModel(INavigationFacade nav, ILogger<Test1ViewModel> logger) : base(logger)
        {
            _nav = nav;
        }

        [ObservableProperty]
        private int _visitCount;

        public Task OnNavigatedToAsync(
            NavigationContext context,
            CancellationToken cancellationToken)
        {
            VisitCount++;
            return Task.CompletedTask;
        }

        [RelayCommand]
        private Task GoBackAsync() => _nav.GoBackAsync();

        [RelayCommand]
        private Task GoForwardToTest2Async() =>
            _nav.NavigateAsync<Test2ViewModel>();
    }
}
