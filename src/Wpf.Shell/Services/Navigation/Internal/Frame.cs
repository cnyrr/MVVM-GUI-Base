using CommunityToolkit.Mvvm.ComponentModel;

namespace Wpf.Shell.Services.Navigation.Internal
{
    /// <summary>
    /// One entry in a tab's navigation history.
    /// 
    /// A frame couples a ViewModel instance with a
    /// cancellation token source for cooperative cancellation of in-flight async work.
    /// 
    /// Frames are constructed by the navigation service on push and when tabs are initialized. They are
    /// removed from the history on discard (branching past them); the service runs the discard
    /// cleanup sequence (cancel CTS, fire <c>OnNavigatedFromAsync(Discarded)</c> if applicable,
    /// dispose if applicable) before dropping the reference.
    /// 
    /// Root frames (the depth-0 frame of each tab) are never discarded; their CTS is created at
    /// frame construction and lives for the application's lifetime.
    /// </summary>
    /// <param name="ViewModel">The ViewModel instance shown when this frame is current.</param>
    /// <param name="Cts">
    /// Cancellation token source for cooperative cancellation of async work owned by this frame.
    /// Cancelled when the frame is discarded; never cancelled while the frame remains in the history.
    /// </param>
    internal sealed record Frame(
        ObservableObject ViewModel,
        CancellationTokenSource Cts);
}
