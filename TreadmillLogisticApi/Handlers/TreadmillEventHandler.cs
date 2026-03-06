namespace TreadmillLogisticApi.Handlers
{
    public interface TreadmillEventHandler<T>
    {
        Task Handle(T @event);
    }
}
