using System;

namespace MEFOBASE.CustomeBackgroundJob
{
    public class MilestoneResponseDto
    {
        public bool Status { get; set; }
        public string Message { get; set; }
    }

    public class PtzPreset
    {
        public Guid CameraId { get; set; }
        public string Name { get; set; }
    }

    public class PtzCenter
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }
        public double Zoom { get; set; }
        public Guid CameraId { get; set; }
    }
}
