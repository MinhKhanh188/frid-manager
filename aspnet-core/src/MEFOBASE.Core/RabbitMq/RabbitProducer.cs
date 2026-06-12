using System;
using System.Text;
using Microsoft.Extensions.Configuration;
using RabbitMQ.Client;

namespace MEFOBASE.RabbitMQ
{
    public class RabbitProducer : IRabbitProducer
    {
        private readonly IConnection _connection;
        private readonly IConfiguration _configuration;

        public RabbitProducer(IConnection connection, IConfiguration configuration)
        {
            _connection = connection;
            _configuration = configuration;
        }

        public void Send(string queue, string message)
        {
            Console.WriteLine(queue);
            using (var channel = _connection.CreateModel())
            {
                // Khai báo exchange (direct)
                channel.ExchangeDeclare(exchange: "MEFOBASE", type: ExchangeType.Direct, durable: true, autoDelete: false);

                // Khai báo queue
                channel.QueueDeclare(queue: queue, durable: true, exclusive: false, autoDelete: false, arguments: null);

                // Bind queue vào exchange với routing key
                channel.QueueBind(queue: queue, exchange: "MEFOBASE", routingKey: queue);

                var body = Encoding.UTF8.GetBytes(message);

                // Publish message
                channel.BasicPublish(exchange: "MEFOBASE", routingKey: queue, basicProperties: null, body: body);
            }
        }
    }
}
