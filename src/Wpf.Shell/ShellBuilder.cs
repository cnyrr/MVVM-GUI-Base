using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Windows;
using Wpf.Shell.Services.Navigation;
using Wpf.Shell.Services.Navigation.Contracts;
using Wpf.Shell.Services.Navigation.Internal;
using Wpf.Shell.Services.Theming;
using Wpf.Shell.Services.Toasts;
using Wpf.Shell.ViewModels;
using Wpf.Shell.ViewModels.Shell;

namespace Wpf.Shell
{
    public sealed class ShellBuilder
    {
        private readonly HostApplicationBuilder _hostBuilder;

        private readonly List<TabRegistration> _tabs = [];
        private readonly List<PageRegistration> _views = [];
        private readonly List<Type> _pages = [];

        private Type? _initialTabType;
        private Func<Window>? _mainWindowFactory;
        private string? _title;
        private bool _built;

        public ShellBuilder(HostApplicationBuilder hostBuilder)
        {
            ArgumentNullException.ThrowIfNull(hostBuilder);
            _hostBuilder = hostBuilder;
        }

        public ShellBuilder AddTab<TRoot, TView>()
            where TRoot : ViewModelBase, IRootViewModel
            where TView : FrameworkElement, new()
        {
            ThrowIfBuilt();

            var type = typeof(TRoot);

            if (_tabs.Any(t => t.RootViewModelType == type))
                throw new InvalidOperationException(
                    $"Tab '{type.Name}' is already registered. Each tab root may be added once.");

            _tabs.Add(new TabRegistration(type));
            _views.Add(new PageRegistration(type, typeof(TView)));
            return this;
        }

        public ShellBuilder AddPage<TViewModel, TView>()
            where TViewModel : ObservableObject
            where TView : FrameworkElement, new()
        {
            ThrowIfBuilt();

            var type = typeof(TViewModel);

            if (typeof(IRootViewModel).IsAssignableFrom(type))
                throw new InvalidOperationException(
                    $"'{type.Name}' is a tab root. Register it with AddTab instead of AddPage.");

            if (_pages.Contains(type))
                throw new InvalidOperationException(
                    $"Page '{type.Name}' is already registered. Each page may be added once.");

            _pages.Add(type);
            _views.Add(new PageRegistration(type, typeof(TView)));
            return this;
        }

        public ShellBuilder WithTitle(string title)
        {
            ThrowIfBuilt();
            ArgumentException.ThrowIfNullOrWhiteSpace(title);

            if (_title is not null)
                throw new InvalidOperationException(
                    "A title is already declared. WithTitle may be called once.");

            _title = title;
            return this;
        }

        public ShellBuilder WithInitialTab<TRoot>()
            where TRoot : ViewModelBase, IRootViewModel
        {
            ThrowIfBuilt();

            if (_initialTabType is not null)
                throw new InvalidOperationException(
                    $"An initial tab is already declared ('{_initialTabType.Name}'). " +
                    "WithInitialTab may be called once.");

            _initialTabType = typeof(TRoot);
            return this;
        }

        public ShellBuilder WithMainWindow<TWindow>()
            where TWindow : Window, new()
        {
            ThrowIfBuilt();

            if (_mainWindowFactory is not null)
                throw new InvalidOperationException(
                    "A main window is already declared. WithMainWindow may be called once.");

            _mainWindowFactory = static () => new TWindow();
            return this;
        }

        public ShellApplication Build()
        {
            ThrowIfBuilt();
            _built = true;

            Validate();

            RegisterFrameworkServices();

            var host = _hostBuilder.Build();

            var navigation = host.Services.GetRequiredService<INavigationService>();
            navigation.InitializeTabs(_tabs);

            return new ShellApplication(host, _initialTabType!, _mainWindowFactory!, _views);
        }

        private void Validate()
        {
            if (_tabs.Count == 0)
                throw new InvalidOperationException(
                    "No tabs registered. Call AddTab<TRoot, TView>() at least once before Build().");

            if (_initialTabType is null)
                throw new InvalidOperationException(
                    "No initial tab declared. Call WithInitialTab<TRoot>() before Build().");

            if (!_tabs.Any(t => t.RootViewModelType == _initialTabType))
                throw new InvalidOperationException(
                    $"Initial tab '{_initialTabType.Name}' was never registered. " +
                    $"Call AddTab<{_initialTabType.Name}, TView>() as well as " +
                    $"WithInitialTab<{_initialTabType.Name}>().");

            if (_mainWindowFactory is null)
                throw new InvalidOperationException(
                    "No main window declared. Call WithMainWindow<TWindow>() before Build().");
        }

        private void RegisterFrameworkServices()
        {
            var services = _hostBuilder.Services;

            services.AddNavigation();
            services.AddTheming();
            services.AddToasts();

            services.AddSingleton(new ShellOptions(_title ?? _hostBuilder.Environment.ApplicationName));
            services.AddSingleton<ShellViewModel>();
            services.AddSingleton<SidebarViewModel>();

            foreach (var tab in _tabs)
                services.AddSingleton(tab.RootViewModelType);

            foreach (var page in _pages)
                services.AddTransient(page);
        }

        private void ThrowIfBuilt()
        {
            if (_built)
                throw new InvalidOperationException(
                    "This ShellBuilder has already been built. Create a new builder rather than " +
                    "reconfiguring or rebuilding this one.");
        }
    }
}