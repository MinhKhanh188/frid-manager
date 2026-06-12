using System;
using Abp.Application.Services.Dto;

namespace MEFOBASE.VehicleControlManager.CommercialPilots.Dtos
{
    public class CommercialPilotApprovalDto : EntityDto
    {
        public string RequestCode { get; set; }

        public string RequestTitle { get; set; }

        public string RequestContent { get; set; }

        public string SubmittedBy { get; set; }

        public long? UserId { get; set; }

        public long? CommercialPilotId { get; set; }
        public DateTime? CreationTime { get; set; }
        public DateTime? ApprovalDate { get; set; }

        public string Status { get; set; }
        public string ReasonApproval { get; set; }

    }
}