using TreadmillLogisticApi.Events;
using TreadmillLogisticApi.Handlers;

namespace TreadmillLogisticApi.EventBus
{
    public interface IEventBus
    {
        Task PublishAsync(TreadmillEvent @event);
        void subscribe<T, TH>()
            where T : TreadmillEvent
            where TH: TreadmillEventHandler<T>;
    }
}
