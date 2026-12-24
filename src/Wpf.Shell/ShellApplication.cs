using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Windows;
using Wpf.Shell.Services.Navigation.Contracts;
using Wpf.Shell.Services.Theming.Contracts;
using Wpf.Shell.ViewModels.Shell;

namespace Wpf.Shell
{
    public sealed class ShellApplication : IAsyncDisposable
    {
        private readonly IHost _host;
        private readonly Type _initialTabType;
        private readonly Func<Window> _mainWindowFactory;

        private bool _started;
        private bool _disposed;

        internal ShellApplication(IHost host, Type initialTabType, Func<Window> mainWindowFactory)
        {
            _host = host;
            _initialTabType = initialTabType;
            _mainWindowFactory = mainWindowFactory;
        }

        public IServiceProvider Services => _host.Services;

        public async Task StartAsync()
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            if (_started)
                throw new InvalidOperationException(
                    "This ShellApplication has already been started.");
            _started = true;

            await _host.StartAsync();

            ApplyInitialTheme();
            await ActivateInitialTabAsync();
            ShowMainWindow();
        }

        private void ApplyInitialTheme()
        {
            var theming = _host.Services.GetRequiredService<ITheming>();
            theming.Apply(Theme.Light);
        }

        private async Task ActivateInitialTabAsync()
        {
            var facade = _host.Services.GetRequiredService<INavigationFacade>();
            var initial = (IRootViewModel)_host.Services.GetRequiredService(_initialTabType);

            await facade.SwitchTabAsync(initial);
        }

        private void ShowMainWindow()
        {
            var shell = _host.Services.GetRequiredService<ShellViewModel>();

            var window = _mainWindowFactory();
            window.DataContext = shell;

            Application.Current.MainWindow = window;
            window.Show();
        }

        public async ValueTask DisposeAsync()
        {
            if (_disposed)
                return;
            _disposed = true;

            await _host.StopAsync();

            if (_host is IAsyncDisposable asyncDisposable)
                await asyncDisposable.DisposeAsync();
            else
                _host.Dispose();
        }
    }
}