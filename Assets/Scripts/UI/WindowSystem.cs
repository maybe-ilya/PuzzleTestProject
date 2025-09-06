using PTP.Core;
using UObject = UnityEngine.Object;

namespace PTP.UI
{
    public sealed class WindowSystem : IWindowSystem
    {
        private WindowsContainer _windowsContainer;
        private IWindow _currentWindow;

        private WindowsContainer WindowsContainer
            => _windowsContainer ??= UObject.FindFirstObjectByType<WindowsContainer>();

        public TWindow ShowWindow<TWindow>() where TWindow : IWindow
        {
            var foundWindow = WindowsContainer.GetWindow<TWindow>();
            if (foundWindow is not TWindow windowToShow)
            {
                return default;
            }

            _currentWindow?.Hide();
            _currentWindow = windowToShow;
            _currentWindow.Show();
            return windowToShow;
        }

        public TWindow ShowWindow<TWindow, TData>(TData data) where TWindow : IConfigurableWindow<TData>
        {
            var foundWindow = WindowsContainer.GetWindow<TWindow>();
            if (foundWindow is not TWindow windowToShow)
            {
                return default;
            }

            _currentWindow?.Hide();
            windowToShow.Configure(data);
            _currentWindow = windowToShow;
            _currentWindow.Show();
            return windowToShow;
        }

        public void HideWindow<TWindow>() where TWindow : IWindow
        {
            if (_currentWindow is TWindow)
            {
                _currentWindow.Hide();
                _currentWindow = null;
                return;
            }

            var windowToHide = WindowsContainer.GetWindow<TWindow>();
            windowToHide?.Hide();
        }
    }
}