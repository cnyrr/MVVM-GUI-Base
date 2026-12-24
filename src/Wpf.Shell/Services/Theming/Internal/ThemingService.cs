using System.Diagnostics;
using System.Windows;
using Wpf.Shell.Services.Theming.Contracts;

namespace Wpf.Shell.Services.Theming.Internal
{
    internal sealed class ThemingService : ITheming
    {
        private static readonly Uri LightUri =
            new("pack://application:,,,/Wpf.Shell;component/Themes/Light.xaml");

        private static readonly Uri DarkUri =
            new("pack://application:,,,/Wpf.Shell;component/Themes/Dark.xaml");

        private ResourceDictionary? _activeThemeDictionary;

        public Theme Current { get; private set; }

        public event EventHandler<Theme>? Changed;

        public void Apply(Theme theme)
        {
            Debug.Assert(
                Application.Current.Dispatcher.CheckAccess(),
                "ITheming.Apply must be called on the UI thread.");

            if (_activeThemeDictionary is not null && Current == theme)
                return;

            var next = new ResourceDictionary { Source = UriFor(theme) };
            var merged = Application.Current.Resources.MergedDictionaries;

            var index = _activeThemeDictionary is null
                ? -1
                : merged.IndexOf(_activeThemeDictionary);

            if (index >= 0)
                merged[index] = next;
            else
                merged.Insert(IndexAfterShellResources(merged), next);

            _activeThemeDictionary = next;
            Current = theme;

            Changed?.Invoke(this, theme);
        }

        private static int IndexAfterShellResources(IList<ResourceDictionary> merged)
        {
            for (var i = 0; i < merged.Count; i++)
            {
                if (merged[i].Source == ShellApplication.ResourcesUri)
                    return i + 1;
            }

            return 0;
        }

        private static Uri UriFor(Theme theme) => theme switch
        {
            Theme.Light => LightUri,
            Theme.Dark => DarkUri,
            _ => throw new ArgumentOutOfRangeException(nameof(theme), theme, "Unknown theme."),
        };
    }
}
