using eShop.Shared.Models.Common;
using Microsoft.Extensions.DependencyInjection;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace eShop.EventBus
{
    public class EventBusRabbitMQ : IEventBus, IDisposable
    {
        private readonly string _hostname = "localhost";
        private readonly string _username = "guest";
        private readonly string _password = "guset";
        private readonly string _exchangeName= "eshop_exchange";
        private IConnection?  _connection;
        private IModel? _channel;
        private readonly Dictionary<string, Type> _eventTypes;
        private readonly IServiceProvider _serviceProvider;

        public EventBusRabbitMQ(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
            _eventTypes = new Dictionary<string, Type>();
            InitializeRabbitMQ();
        }
        //初始化RabbitMQ连接
        private void InitializeRabbitMQ()
        {
            var factory = new ConnectionFactory()
            {
                HostName = _hostname,
                UserName = _username,
                Password = _password,
            };
            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();

            _channel.ExchangeDeclare(exchange: _exchangeName, type: ExchangeType.Fanout, durable: true);
            _connection.ConnectionShutdown += OnConnectionShutdown;//委托链追加

        }

        private void OnConnectionShutdown(object?sender,ShutdownEventArgs e)
        {
            //重连逻辑，简化版
            InitializeRabbitMQ();
        }
        //自动释放
        public void Dispose()
        {
            _channel?.Dispose();
            _connection?.Dispose(); 
        }
        //发布事件
        public async Task PublishAsync(IntegrationEvent @event)
        {
            if (_channel == null) return;
            var eventName=@event.GetType().Name;
            var message=JsonSerializer.Serialize(@event);
            var body=Encoding.UTF8.GetBytes(message);

            var properties=_channel.CreateBasicProperties();
            properties.DeliveryMode = 2;//持久化

            _channel.BasicPublish(
                    exchange: _exchangeName,
                    routingKey: "",
                    basicProperties: properties,
                    body: body
                );

            await Task.CompletedTask;           
        }
        //订阅事件
        public void Subscribe<T, TH>()
            where T : IntegrationEvent
            where TH : IIntegrationEventHandler<T>
        {
            var eventName = typeof(T).Name;
            _eventTypes.Add(eventName,typeof(T));

            var queueName = _channel.QueueDeclare().QueueName;
            _channel.QueueBind(queue: queueName, exchange: _exchangeName, routingKey: "");

            var consumer = new EventingBasicConsumer(_channel);
            consumer.Received += async (model, ea) =>
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);
                await ProcessEvent(eventName, message);
            };

            _channel.BasicConsume(queue:queueName,autoAck:true,consumer:consumer);
        }
        //处理接收到的事件
        private async Task ProcessEvent(string eventName, string message)
        {
            if (_eventTypes.TryGetValue(eventName, out var eventType)) 
            { 
                var @event=JsonSerializer.Deserialize(message,eventType);
                if (@event == null) return;

                //多线程处理事件
                await Task.Run(async () =>
                {
                    using var scope=_serviceProvider.CreateScope();
                    var handlerType=typeof(IIntegrationEventHandler<>).MakeGenericType(eventType);
                    var handler=scope.ServiceProvider.GetService(handlerType);
                    if(handler==null) return;

                    var method = handlerType.GetMethod("Handle");
                    if (method != null) 
                    {
                        await (Task)method.Invoke(handler, new[] { @event });
                    }
                });
            }
        }
    }
}
