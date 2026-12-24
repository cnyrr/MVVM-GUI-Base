using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using System.ComponentModel;
using Wpf.Shell.Services.Navigation.Contracts;
using Wpf.Shell.ViewModels.Toasts;

namespace Wpf.Shell.ViewModels.Shell
{
    internal sealed partial class ShellViewModel : ViewModelBase
    {
        private readonly INavigationFacade _nav;
        private readonly SidebarViewModel _sidebar;
        private readonly ToastHostViewModel _toastHost;

        public ShellViewModel(
            INavigationFacade nav,
            SidebarViewModel sidebar,
            ToastHostViewModel toastHost,
            ILogger<ShellViewModel> logger)
            : base(logger)
        {
            _nav = nav;
            _sidebar = sidebar;
            _toastHost = toastHost;

            _nav.PropertyChanged += OnNavigationPropertyChanged;
        }

        public ObservableObject? CurrentViewModel => _nav.CurrentViewModel;

        public SidebarViewModel Sidebar => _sidebar;

        public ToastHostViewModel ToastHost => _toastHost;

        [ObservableProperty]
        private bool _isSidebarExpanded;

        [RelayCommand]
        private void ToggleSidebar() => IsSidebarExpanded = !IsSidebarExpanded;

        private void OnNavigationPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case nameof(INavigationFacade.CurrentViewModel):
                    OnPropertyChanged(nameof(CurrentViewModel));
                    break;
                case nameof(INavigationFacade.ActiveTab):
                    IsSidebarExpanded = false;
                    break;
            }
        }
    }
}
