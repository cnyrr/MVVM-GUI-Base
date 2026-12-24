namespace Wpf.Shell.Services.Toasts.Contracts
{
    public sealed record ToastOptions
    {
        public ToastSeverity Severity { get; init; } = ToastSeverity.Info;

        public ToastDuration Duration { get; init; } = ToastDuration.Normal;
    }
}
