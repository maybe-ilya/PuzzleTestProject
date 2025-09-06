namespace PTP.Core
{
    public interface IFactory<out TOut>
    {
        TOut Create();
    }

    public interface IFactory<out TOut, in TIn>
    {
        TOut Create(TIn param);
    }

    public interface IFactory<out TOut, in TIn1, in TIn2>
    {
        TOut Create(TIn1 param1, TIn2 param2);
    }
}