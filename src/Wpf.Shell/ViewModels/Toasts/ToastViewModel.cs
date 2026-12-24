using CommunityToolkit.Mvvm.ComponentModel;
using Wpf.Shell.Services.Toasts.Contracts;

namespace Wpf.Shell.ViewModels.Toasts
{
    internal sealed partial class ToastViewModel : ObservableObject
    {
        public ToastViewModel(string message, ToastSeverity severity, bool isSticky)
        {
            Message = message;
            Severity = severity;
            IsSticky = isSticky;
        }

        public string Message { get; }

        public ToastSeverity Severity { get; }

        public bool IsSticky { get; }
    }
}
