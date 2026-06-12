using System;
using Abp.Application.Services.Dto;

namespace MEFOBASE.VehicleControlManager.AirTransportPilots.Dtos
{
    public class PilotApprovalRequestsDto : EntityDto
    {
        public string RequestCode { get; set; }

        public string RequestTitle { get; set; }

        public string RequestContent { get; set; }

        public string SubmittedBy { get; set; }

        public long? UserId { get; set; }

        public long? AirTransportPilotId { get; set; }
        public DateTime? CreationTime { get; set; }
        public DateTime? ApprovalDate { get; set; }

        public string Status { get; set; }
        public string ReasonApproval { get; set; }

    }
}