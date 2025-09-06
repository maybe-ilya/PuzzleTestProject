namespace PTP.Core
{
    public interface IWindow
    {
        void Show();
        void Hide();
    }

    public interface IConfigurableWindow<in TData> : IWindow
    {
        void Configure(TData data);
    }
}