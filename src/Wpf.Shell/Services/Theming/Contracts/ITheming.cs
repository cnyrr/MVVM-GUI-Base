namespace Wpf.Shell.Services.Theming.Contracts
{
    public interface ITheming
    {
        Theme Current { get; }

        void Apply(Theme theme);

        event EventHandler<Theme>? Changed;
    }
}
