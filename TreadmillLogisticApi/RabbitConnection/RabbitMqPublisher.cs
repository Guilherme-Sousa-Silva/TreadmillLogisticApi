//using RabbitMQ.Client;
//using System.Text;
//using System.Text.Json;

//namespace TreadmillLogisticApi.RabbitConnection
//{
//    public class RabbitMqPublisher(RabbitMQConnection _rabbitConnection)
//    {
//        public async Task PublishAsync<T>(string queue, T data)
//        {
//            var conn = await _rabbitConnection.CreateConnection();
//            var channel = await conn.CreateChannelAsync();

//            await channel.QueueDeclareAsync(queue, false, false, false);

//            var json = JsonSerializer.Serialize(data);
//            var body = Encoding.UTF8.GetBytes(json);

//            await channel.BasicPublishAsync(
//                exchange: "",
//                routingKey: queue,
//                body: body
//            );
//        }
//    }
//}
