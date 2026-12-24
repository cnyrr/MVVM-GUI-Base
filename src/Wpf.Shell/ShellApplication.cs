using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Windows;
using Wpf.Shell.Services.Navigation.Contracts;
using Wpf.Shell.Services.Theming.Contracts;
using Wpf.Shell.ViewModels.Shell;
using Wpf.Shell.Views.Shell;

namespace Wpf.Shell
{
    public sealed class ShellApplication : IAsyncDisposable
    {
        internal static readonly Uri ResourcesUri =
            new("pack://application:,,,/Wpf.Shell;component/Wpf.Shell.xaml");

        private readonly IHost _host;
        private readonly Type _initialTabType;
        private readonly Func<Window> _mainWindowFactory;
        private readonly IReadOnlyList<ViewRegistration> _views;

        private bool _started;
        private bool _disposed;

        internal ShellApplication(
            IHost host,
            Type initialTabType,
            Func<Window> mainWindowFactory,
            IReadOnlyList<ViewRegistration> views)
        {
            _host = host;
            _initialTabType = initialTabType;
            _mainWindowFactory = mainWindowFactory;
            _views = views;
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

            LoadResources();
            MapViews();
            ApplyInitialTheme();
            await ActivateInitialTabAsync();
            ShowMainWindow();
        }

        private static void LoadResources()
        {
            var merged = Application.Current.Resources.MergedDictionaries;

            if (!merged.Any(d => d.Source == ResourcesUri))
                merged.Insert(0, new ResourceDictionary { Source = ResourcesUri });
        }

        private void MapViews()
        {
            foreach (var (viewModelType, viewType) in _views)
            {
                var template = new DataTemplate(viewModelType)
                {
                    VisualTree = new FrameworkElementFactory(viewType),
                };

                Application.Current.Resources[template.DataTemplateKey] = template;
            }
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

            if (window.Content is not null)
                throw new InvalidOperationException(
                    $"'{window.GetType().Name}' must not set its own content. The shell provides it.");

            window.DataContext = shell;
            window.Content = new ShellView();

            Application.Current.MainWindow = window;
            window.Show();
        }

        public async ValueTask DisposeAsync()
        {
            if (_disposed)
                return;
            _disposed = true;

            await _host.StopAsync().ConfigureAwait(false);

            if (_host is IAsyncDisposable asyncDisposable)
                await asyncDisposable.DisposeAsync().ConfigureAwait(false);
            else
                _host.Dispose();
        }
    }
}
