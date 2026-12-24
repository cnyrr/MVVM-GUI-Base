namespace Wpf.Shell.Services.Navigation.Contracts
{
    /// <summary>
    /// Contract identifying a ViewModel that serves as the root of a tab.
    ///
    /// Root ViewModels are singletons in the DI container — they live for the application's
    /// lifetime and preserve state across tab switches. They cannot be popped from
    /// the navigation history.
    ///
    /// Implementing this interface is the compile-time gate for tab registration:
    /// <see cref="Wpf.Shell.ShellBuilder.AddTab{TRoot, TView}"/> requires
    /// <c>TRoot : ViewModelBase, IRootViewModel</c>. Detail ViewModels (transient, pushed onto
    /// the history above a root) do not implement this interface.
    /// </summary>
    public interface IRootViewModel
    {
        /// <summary>
        /// Display label shown in the sidebar. The sidebar does not watch for changes, so the
        /// value must stay the same for the application's lifetime.
        /// </summary>
        string TabLabel { get; }
    }
}
