//using RabbitMQ.Client;
//using System.Text;
//using System.Text.Json;
//using TreadmillLogisticApi.Events;
//using TreadmillLogisticApi.Handlers;
//using TreadmillLogisticApi.RabbitConnection;

//namespace TreadmillLogisticApi.EventBus
//{
//    public class EventBusRabbitMQ(RabbitMQConnection _rabbitMQConnection) : IEventBus
//    {
//        public async Task PublishAsync(TreadmillEvent @event)
//        {
//            using var conn = await _rabbitMQConnection.CreateConnection();
//            var channel = await conn.CreateChannelAsync();
            
//            var eventName = "collect_event_queue";

//            await channel.QueueDeclareAsync(
//                queue: eventName,
//                durable: true,
//                exclusive: false,
//                autoDelete: false);

//            var message = JsonSerializer.Serialize(@event);
//            var body = Encoding.UTF8.GetBytes(message);

//            await channel.BasicPublishAsync(
//                exchange: "",
//                routingKey: eventName,
//                body: body
//            );
//        }

//        public void Subscribe<T, TH>()
//            where T : TreadmillEvent
//            where TH : TreadmillEventHandler<T>
//        {
//            throw new NotImplementedException();
//        }
//    }
//}
