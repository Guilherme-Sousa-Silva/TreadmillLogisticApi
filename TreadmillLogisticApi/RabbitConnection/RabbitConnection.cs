using RabbitMQ.Client;

namespace TreadmillLogisticApi.RabbitConnection
{
    public class RabbitConnection
    {
        public async Task<IConnection> CreateConnection()
        {
            var factory = new ConnectionFactory()
            {
                HostName = "localhost",
                UserName = "guest",
                Password = "guest"
            };

            return await factory.CreateConnectionAsync();
        }
    }
}
