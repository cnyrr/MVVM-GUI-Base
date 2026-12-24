using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using System.ComponentModel;
using Wpf.Shell.Services.Navigation.Contracts;

namespace Wpf.Shell.ViewModels.Shell
{
    internal sealed partial class SidebarViewModel : ViewModelBase
    {
        private readonly INavigationFacade _nav;

        public SidebarViewModel(INavigationFacade nav, ShellOptions options, ILogger<SidebarViewModel> logger)
            : base(logger)
        {
            _nav = nav;
            Title = options.Title;

            var items = new List<TabItemViewModel>();
            foreach (var root in _nav.Tabs)
                items.Add(new TabItemViewModel(root));
            Tabs = items;

            _nav.PropertyChanged += OnNavigationPropertyChanged;

            UpdateActive();
        }

        public string Title { get; }

        public IReadOnlyList<TabItemViewModel> Tabs { get; }

        [RelayCommand]
        private Task SwitchTabAsync(TabItemViewModel? item)
        {
            if (item is null)
                return Task.CompletedTask;
            return _nav.SwitchTabAsync(item.Root);
        }

        private void OnNavigationPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(INavigationFacade.ActiveTab))
                UpdateActive();
        }

        private void UpdateActive()
        {
            var active = _nav.ActiveTab;
            foreach (var item in Tabs)
                item.IsActive = ReferenceEquals(item.Root, active);
        }
    }
}
