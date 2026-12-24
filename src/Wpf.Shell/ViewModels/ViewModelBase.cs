using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.Logging;

namespace Wpf.Shell.ViewModels
{
    public abstract class ViewModelBase : ObservableObject
    {
        protected ILogger Logger { get; }

        protected ViewModelBase(ILogger logger)
        {
            Logger = logger;
        }
    }
}
