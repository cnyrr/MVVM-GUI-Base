using CommunityToolkit.Mvvm.ComponentModel;
using Wpf.Shell.Services.Navigation.Contracts;

namespace Wpf.Shell.ViewModels.Shell
{
    internal sealed partial class TabItemViewModel : ObservableObject
    {
        public TabItemViewModel(IRootViewModel root)
        {
            Root = root;
        }

        public IRootViewModel Root { get; }

        public string Label => Root.TabLabel;

        [ObservableProperty]
        private bool _isActive;
    }
}
