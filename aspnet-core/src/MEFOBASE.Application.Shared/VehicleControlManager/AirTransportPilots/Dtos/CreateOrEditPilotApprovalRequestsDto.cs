using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace MEFOBASE.VehicleControlManager.AirTransportPilots.Dtos
{
    public class CreateOrEditPilotApprovalRequestsDto : EntityDto<int?>
    {

        [Required]
        [StringLength(PilotApprovalRequestsConsts.MaxRequestCodeLength, MinimumLength = PilotApprovalRequestsConsts.MinRequestCodeLength)]
        public string RequestCode { get; set; }

        [Required]
        [StringLength(PilotApprovalRequestsConsts.MaxRequestTitleLength, MinimumLength = PilotApprovalRequestsConsts.MinRequestTitleLength)]
        public string RequestTitle { get; set; }

        [Required]
        public string RequestContent { get; set; }

        [StringLength(PilotApprovalRequestsConsts.MaxSubmittedByLength, MinimumLength = PilotApprovalRequestsConsts.MinSubmittedByLength)]
        public string SubmittedBy { get; set; }

        public long? UserId { get; set; }

        public long? AirTransportPilotId { get; set; }

    }
}