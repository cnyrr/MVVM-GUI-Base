using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using System.Collections.ObjectModel;
using System.Windows.Threading;
using Wpf.Shell.Services.Toasts.Internal;

namespace Wpf.Shell.ViewModels.Toasts
{
    internal sealed partial class ToastHostViewModel : ViewModelBase
    {
        private const int VisibleCap = 3;
        private static readonly TimeSpan TickInterval = TimeSpan.FromMilliseconds(100);

        private readonly Queue<ToastViewModel> _queue = new();
        private readonly Dictionary<ToastViewModel, DateTime> _expiresAt = new();
        private readonly Dictionary<ToastViewModel, TimeSpan> _scheduledDuration = new();
        private readonly DispatcherTimer _timer;

        private DateTime? _pauseStartedAt;

        public ToastHostViewModel(ILogger<ToastHostViewModel> logger)
            : base(logger)
        {
            _timer = new DispatcherTimer(DispatcherPriority.Background)
            {
                Interval = TickInterval,
            };
            _timer.Tick += OnTick;
        }

        public ObservableCollection<ToastViewModel> VisibleToasts { get; } = new();

        public void Enqueue(ToastViewModel toast, TimeSpan duration)
        {
            if (VisibleToasts.Count < VisibleCap)
            {
                Promote(toast, duration);
            }
            else
            {
                _queue.Enqueue(toast);
                _scheduledDuration[toast] = duration;
            }
        }

        [RelayCommand]
        private void Pause()
        {
            if (_pauseStartedAt is not null)
                return;

            _pauseStartedAt = DateTime.UtcNow;
        }

        [RelayCommand]
        private void Resume()
        {
            if (_pauseStartedAt is null)
                return;

            var pauseDuration = DateTime.UtcNow - _pauseStartedAt.Value;
            _pauseStartedAt = null;

            foreach (var key in new List<ToastViewModel>(_expiresAt.Keys))
            {
                _expiresAt[key] = _expiresAt[key] + pauseDuration;
            }
        }

        [RelayCommand]
        private void DismissToast(ToastViewModel? toast)
        {
            if (toast is null)
                return;

            Remove(toast);
            DrainQueue();
        }

        private void Promote(ToastViewModel toast, TimeSpan duration)
        {
            VisibleToasts.Insert(0, toast);

            if (!toast.IsSticky)
            {
                _scheduledDuration[toast] = duration;
                _expiresAt[toast] = DateTime.UtcNow + duration;
                EnsureTimerRunning();
            }
        }

        private void Remove(ToastViewModel toast)
        {
            VisibleToasts.Remove(toast);
            _expiresAt.Remove(toast);
            _scheduledDuration.Remove(toast);

            if (_expiresAt.Count == 0)
                _timer.Stop();
        }

        private void DrainQueue()
        {
            while (VisibleToasts.Count < VisibleCap && _queue.Count > 0)
            {
                var next = _queue.Dequeue();
                var duration = _scheduledDuration.TryGetValue(next, out var d)
                    ? d
                    : TimeSpan.FromSeconds(3.5);
                _scheduledDuration.Remove(next);

                Promote(next, duration);
            }
        }

        private void EnsureTimerRunning()
        {
            if (!_timer.IsEnabled)
                _timer.Start();
        }

        private void OnTick(object? sender, EventArgs e)
        {
            if (_pauseStartedAt is not null)
                return;

            var now = DateTime.UtcNow;

            List<ToastViewModel>? expired = null;
            foreach (var (toast, expiresAt) in _expiresAt)
            {
                if (expiresAt <= now)
                {
                    expired ??= new List<ToastViewModel>();
                    expired.Add(toast);
                }
            }

            if (expired is null)
                return;

            foreach (var toast in expired)
                Remove(toast);

            DrainQueue();
        }
    }
}