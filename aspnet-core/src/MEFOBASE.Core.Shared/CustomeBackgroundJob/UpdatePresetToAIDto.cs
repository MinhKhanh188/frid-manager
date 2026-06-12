namespace MEFOBASE.CustomeBackgroundJob
{
    public class UpdatePresetToAIDto
    {
        public string deviceCode { get; set; }
        public string preset { get; set; }
    }  
    
    public class ResponseUpdatePresetToAIDto
    {
        public bool status { get; set; }
        public string message { get; set; }
    }


    public class RequestSyncPresetDto
    {
        public string deviceCode { get; set; }
    }

    public class ResponseSyncPresetDto
    {
        public bool status { get; set; }
        public string message { get; set; }
        public bool isLock { get; set; }
        public string deviceCode { get; set; }
        public string cameraId { get; set; }
        public string preset { get; set; }

    }
    public class ResponsePropertiesModel
    {
        public bool status { get; set; }
        public string message { get; set; }
        public double zoom { get; set; }
        public double pan { get; set; }
        public double tilt { get; set; }
    }
    public class BiometricDto
    {
        public string passengerId { get; set; }
        public string fullname { get; set; }
        public string embbeding { get; set; }
        public string pdf417raw { get; set; }
        public string airlineCode { get; set; }
        public string flightCode { get; set; }
        public string flightNo { get; set; }
        public string flightDate { get; set; }
        public string route { get; set; }
        public string seat { get; set; }
    }
 

}
