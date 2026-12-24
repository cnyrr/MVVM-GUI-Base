using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using Wpf.Shell.Services.Navigation.Contracts;
using Wpf.Shell.ViewModels;

namespace Wpf.Shell.Bench.ViewModels.TestScaling
{
    public sealed partial class TestScalingRootViewModel : ViewModelBase, IRootViewModel
    {
        public string TabLabel => "Scale Test";

        private readonly INavigationFacade _nav;

        public TestScalingRootViewModel(INavigationFacade nav, ILogger<TestScalingRootViewModel> logger)
            : base(logger)
        {
            _nav = nav;
        }

        [RelayCommand]
        private Task GoToStressTestAsync() => _nav.NavigateAsync(new Open<TestStressViewModel>());
    }
}