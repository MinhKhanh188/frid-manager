using System;
using Abp.Application.Services.Dto;

namespace MEFOBASE.TransportManagement.Aircrafts.Dtos
{
    public class AircraftApprovalDto : EntityDto<long>
    {
        public string Code { get; set; }

        public string Name { get; set; }

        public string Content { get; set; }

        public string Status { get; set; }

        public int AircraftId { get; set; }

        public long SubmitterUserId { get; set; }

        public long ApproverUserId { get; set; }
        public string AircraftDocument { get; set; }
        public DateTime CreationTime { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public DateTime? SubmissionTime { get; set; }
        public string RejectReason { get; set; }
    }
}