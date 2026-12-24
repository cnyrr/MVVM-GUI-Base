using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using Wpf.Shell.Services.Navigation.Contracts;
using Wpf.Shell.ViewModels;

namespace Wpf.Shell.Bench.ViewModels.Test
{
    public sealed partial class Test2ViewModel
        : ViewModelBase,
          INavigationGuard
    {
        private readonly INavigationFacade _nav;

        public Test2ViewModel(INavigationFacade nav, ILogger<Test2ViewModel> logger) : base(logger)
        {
            _nav = nav;
        }

        [ObservableProperty]
        private bool _allowLeaving = true;

        public Task<bool> CanNavigateAwayAsync()
        {
            return Task.FromResult(AllowLeaving);
        }

        [RelayCommand]
        private Task GoBackAsync() => _nav.GoBackAsync();
    }
}
