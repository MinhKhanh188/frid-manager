using System;
using System.Text;
using System.Threading.Tasks;
using Abp.Dependency;
using Abp.Domain.Uow;
using MEFOBASE.SignalR;
using MEFOBASE.Web.RabbitMQ.Dto;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using BiometricDto = MEFOBASE.CustomeBackgroundJob.BiometricDto;

namespace MEFOBASE.Web.RabbitMQ
{
	public class RabbitConsumer : IRabbitConsumer, ITransientDependency
	{
		private readonly ILogger<BiometricDto> _logger;
		private readonly IModel _model;
		private readonly IConnection _connection;
		private readonly IUnitOfWorkManager _unitOfWorkManager;
		private readonly Abp.ObjectMapping.IObjectMapper _mapper;
		private readonly RabbitQueue _rabbitQueue;
		private readonly RabbitMQConfig _rabbitMQConfig;
		private readonly ISignalRCommonCommunicator _signalRCommonCommunicator;
		private readonly string patternImg = @"\bhttps?:\/\/\S+\.(jpg|jpeg|png|gif|bmp)\b";


		public RabbitConsumer(
			ILogger<BiometricDto> logger,
			IConnection connection,
			IUnitOfWorkManager unitOfWorkManager,
			Abp.ObjectMapping.IObjectMapper mapper,
			RabbitQueue rabbitQueue,
			RabbitMQConfig rabbitMQConfig,
			ISignalRCommonCommunicator signalRCommonCommunicator
			)
		{
			_logger = logger;
			_connection = connection;
			_model = _connection.CreateModel();
			_rabbitQueue = rabbitQueue;
			_unitOfWorkManager = unitOfWorkManager;
			_mapper = mapper;
			_signalRCommonCommunicator = signalRCommonCommunicator;
			_rabbitMQConfig = rabbitMQConfig;
		}

		public async Task ReadMessagesAsync()
		{
			if (_rabbitMQConfig.IsActive)
			{
				ReadDetectBiometric();
			}
			await Task.CompletedTask;
		}
		private void ReadDetectBiometric()
		{
			var consumer = new EventingBasicConsumer(_model);
			consumer.Received += Consumer_Received;
			_model.BasicConsume(_rabbitQueue.BiometricQueue, false, consumer);
		}

		private async void Consumer_Received(object ch, BasicDeliverEventArgs ea)
		{
			try
			{

				var body = ea.Body.ToArray();
				var message = Encoding.UTF8.GetString(body);
				var data = JsonConvert.DeserializeObject<BiometricDto>(message);

				var ColorConsole = Console.ForegroundColor;
				Console.ForegroundColor = ConsoleColor.Green;
				Console.WriteLine("ReceiverBiometricQuere: " + message);
				Console.ForegroundColor = ColorConsole;

				// xử lý data từ Rabbit xuống database

				using (var uow = _unitOfWorkManager.Begin())
				{
					// insert data

				}
			}
			catch (Exception exa)
			{
				_logger.LogError(exa.Message, exa);
			}
			_model.BasicAck(ea.DeliveryTag, false);
		}
	}
}
