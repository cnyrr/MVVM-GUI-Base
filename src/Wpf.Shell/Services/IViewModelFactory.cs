using CommunityToolkit.Mvvm.ComponentModel;

namespace Wpf.Shell.Services
{
    internal interface IViewModelFactory
    {
        TViewModel Create<TViewModel>() where TViewModel : ObservableObject;
    }
}
