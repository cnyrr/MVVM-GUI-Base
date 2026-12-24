using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Windows;
using Wpf.Shell.Bench.ViewModels.Test;
using Wpf.Shell.Bench.ViewModels.TestScaling;
using Wpf.Shell.Bench.ViewModels.TestToasts;

namespace Wpf.Shell.Bench
{
    public partial class App : Application
    {
        private ShellApplication? _app;

        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var hostBuilder = Host.CreateApplicationBuilder(e.Args);

            hostBuilder.Services.AddTransient<Test1ViewModel>();
            hostBuilder.Services.AddTransient<Test2ViewModel>();
            hostBuilder.Services.AddTransient<TestStressViewModel>();

            _app = new ShellBuilder(hostBuilder)
                .AddTab<TestRootViewModel>()
                .AddTab<TestToastsRootViewModel>()
                .AddTab<TestScalingRootViewModel>()
                .WithInitialTab<TestRootViewModel>()
                .WithMainWindow<MainWindow>()
                .Build();

            await _app.StartAsync();
        }

        protected override async void OnExit(ExitEventArgs e)
        {
            if (_app is not null)
            {
                await _app.DisposeAsync();
                _app = null;
            }

            base.OnExit(e);
        }
    }
}
