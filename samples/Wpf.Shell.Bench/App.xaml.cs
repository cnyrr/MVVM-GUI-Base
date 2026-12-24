using Microsoft.Extensions.Hosting;
using System.Windows;
using Wpf.Shell.Bench.ViewModels.Test;
using Wpf.Shell.Bench.ViewModels.TestScaling;
using Wpf.Shell.Bench.ViewModels.TestToasts;
using Wpf.Shell.Bench.Views.Test;
using Wpf.Shell.Bench.Views.TestScaling;
using Wpf.Shell.Bench.Views.TestToasts;

namespace Wpf.Shell.Bench
{
    public partial class App : Application
    {
        private ShellApplication? _app;

        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var hostBuilder = Host.CreateApplicationBuilder(e.Args);

            _app = new ShellBuilder(hostBuilder)
                .WithTitle("GUI Base")
                .AddTab<TestRootViewModel, TestRootView>()
                .AddTab<TestToastsRootViewModel, TestToastsRootView>()
                .AddTab<TestScalingRootViewModel, TestScalingRootView>()
                .AddPage<Test1ViewModel, Test1View>()
                .AddPage<Test2ViewModel, Test2View>()
                .AddPage<TestStressViewModel, TestStressView>()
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
