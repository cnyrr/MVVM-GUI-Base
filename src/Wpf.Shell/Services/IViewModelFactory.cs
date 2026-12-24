using CommunityToolkit.Mvvm.ComponentModel;

namespace Wpf.Shell.Services
{
    public interface IViewModelFactory
    {
        TViewModel Create<TViewModel>() where TViewModel : ObservableObject;
    }
}
