using MassTransit;
using TreadmillLogisticApi.Events;

namespace TreadMill.CollectEventConsumer
{
    public class CollectEventConsumer(
        ILogger<CollectEventConsumer> logger) : IConsumer<CollectEvent>
    {
        public async Task Consume(ConsumeContext<CollectEvent> context)
        {
            var message = context.Message;

            Console.WriteLine($"Pedido recebido: {message.CollectId}");

            await Task.CompletedTask;
        }
    }
}
