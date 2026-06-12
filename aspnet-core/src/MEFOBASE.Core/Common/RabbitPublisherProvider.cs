using Abp.BackgroundJobs;
using Abp.Dependency;
using Abp.Domain.Uow;
using MEFOBASE.CustomeBackgroundJob;
using MEFOBASE.Infrastructure.Repositories;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using RabbitMQ.Client;
using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace MEFOBASE.Common
{
    public class RabbitPublisherProvider : ISingletonDependency
    {

        private readonly IBackgroundJobManager _backgroundJobManager;
        private readonly ILogger<RabbitPublisherProvider> _logger;
        private readonly IModel _model;
        private readonly IConnection _connection;
        private IUnitOfWorkManager _unitOfWorkManager;

        public RabbitPublisherProvider(
            IBackgroundJobManager backgroundJobManager,
            ILogger<RabbitPublisherProvider> logger,
            IConnection connection,
            IUnitOfWorkManager unitOfWorkManager

            )
        {
            _backgroundJobManager = backgroundJobManager;
            _connection = connection;
            _model = _connection.CreateModel();
            _unitOfWorkManager = unitOfWorkManager;
            _logger = logger;
        }
        /// <summary>
        /// Api gửi thông tin cấu hình cam
        /// </summary>
        /// <param name="idCam"></param>
        /// <param name="status"></param>
        public async Task PushToQueue(long idCam, string status)
        {
            await _unitOfWorkManager.WithUnitOfWork(async () =>
            {
                // Gửi Config Cam đến RabbitMQ để cấu hình AI


            });
        }

        public async Task CallAPIAIBox(string IPBox, object param)
        {
            ResponseUpdatePresetToAIDto responseDto = new ResponseUpdatePresetToAIDto();
            using (HttpClient client = new HttpClient())
            {
                // lấy danh sách preset
                string url = $"http://{IPBox}:8892/api/camera/configCamera";
                try
                {
                    // Chuyển dữ liệu thành JSON
                    string jsonData = JsonConvert.SerializeObject(param);
                    _logger.LogWarning("Config camera: " + jsonData);
                    StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");


                    // Gửi yêu cầu POST tới API
                    HttpResponseMessage response = await client.PostAsync(url, content);

                    // Kiểm tra xem phản hồi có thành công không
                    response.EnsureSuccessStatusCode();

                    // Đọc nội dung phản hồi
                    string responseBody = await response.Content.ReadAsStringAsync();
                    responseDto = JsonConvert.DeserializeObject<ResponseUpdatePresetToAIDto>(responseBody);
                    if (responseDto.status == false)
                    {
                        _logger.LogError("Fail call API", responseDto.message);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex.Message, ex);
                }
            }
        }

        public async Task SendEventToAIServer(object param)
        {
            string messageBody = JsonConvert.SerializeObject(param);
            var body = Encoding.UTF8.GetBytes(messageBody);
            _model.BasicPublish("MEFOBASE", "ReCheckEvent", body: body);
        }
    }
}

