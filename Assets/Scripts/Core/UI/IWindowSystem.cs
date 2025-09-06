namespace PTP.Core
{
    public interface IWindowSystem
    {
        TWindow ShowWindow<TWindow>() where TWindow : IWindow;
        TWindow ShowWindow<TWindow, TData>(TData data) where TWindow : IConfigurableWindow<TData>;
        void HideWindow<TWindow>() where TWindow : IWindow;
    }
}