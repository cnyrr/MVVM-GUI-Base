namespace Wpf.Shell.Services.Toasts.Contracts
{
    public interface IToastService
    {
        void Show(string message, ToastOptions? options = null);

        void Info(string message, ToastDuration duration = ToastDuration.Normal);

        void Success(string message, ToastDuration duration = ToastDuration.Normal);

        void Warning(string message, ToastDuration duration = ToastDuration.Normal);

        void Error(string message);
    }
}
