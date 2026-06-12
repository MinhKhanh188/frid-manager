namespace MEFOBASE.Web.RabbitMQ.Dto
{
    public class RabbitMQConfig
    {
        public bool IsActive { get; set; }
        public string Host { get; set; }
        public int Port { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
    }

    public class RabbitQueue
    {
        public string BiometricQueue { get; set; }
        public string DetectEventQueue { get; set; }
        public string AnalysisResultQueue { get; set; }
    }


}
