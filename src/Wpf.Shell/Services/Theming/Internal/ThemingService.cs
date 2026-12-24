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

            if (_activeThemeDictionary is not null)
            {
                var index = merged.IndexOf(_activeThemeDictionary);
                if (index >= 0)
                    merged[index] = next;
                else
                    merged.Add(next);
            }
            else
            {
                merged.Add(next);
            }

            _activeThemeDictionary = next;
            Current = theme;

            Changed?.Invoke(this, theme);
        }

        private static Uri UriFor(Theme theme) => theme switch
        {
            Theme.Light => LightUri,
            Theme.Dark => DarkUri,
            _ => throw new ArgumentOutOfRangeException(nameof(theme), theme, "Unknown theme."),
        };
    }
}
