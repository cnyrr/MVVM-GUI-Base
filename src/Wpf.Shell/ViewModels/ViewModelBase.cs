using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.Logging;

namespace Wpf.Shell.ViewModels
{
    public abstract partial class ViewModelBase : ObservableObject
    {
        [ObservableProperty]
        private string _name = "unlabeled";

        protected ILogger Logger { get; }

        protected ViewModelBase(ILogger logger)
        {
            Logger = logger;
        }
    }
}