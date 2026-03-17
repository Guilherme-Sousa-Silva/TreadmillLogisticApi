using MassTransit;
using TreadmillLogisticApi.Events;
using TreadmillLogisticApi.Interfaces;

namespace TreadmillLogisticApi.Services
{
    public class EventService(IPublishEndpoint _publishEndpoint) : IEventService
    {
        public async Task SendEvent()
        {
            var collectEvent = new CollectEvent
            {
                CollectId = 1,
                Name = "teste do gui"
            };

            await _publishEndpoint.Publish(collectEvent);
        }
    }
}
