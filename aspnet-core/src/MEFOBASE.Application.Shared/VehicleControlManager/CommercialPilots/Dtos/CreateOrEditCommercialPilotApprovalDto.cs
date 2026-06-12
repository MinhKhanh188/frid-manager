using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using MEFOBASE.VehicleControlManager.CommercialPilots;

namespace MEFOBASE.VehicleControlManager.CommercialPilots.Dtos
{
    public class CreateOrEditCommercialPilotApprovalDto : EntityDto<int?>
    {

        [Required]
        [StringLength(CommercialPilotApprovalConsts.MaxRequestCodeLength, MinimumLength = CommercialPilotApprovalConsts.MinRequestCodeLength)]
        public string RequestCode { get; set; }

        [Required]
        [StringLength(CommercialPilotApprovalConsts.MaxRequestTitleLength, MinimumLength = CommercialPilotApprovalConsts.MinRequestTitleLength)]
        public string RequestTitle { get; set; }

        [Required]
        public string RequestContent { get; set; }

        [StringLength(CommercialPilotApprovalConsts.MaxSubmittedByLength, MinimumLength = CommercialPilotApprovalConsts.MinSubmittedByLength)]
        public string SubmittedBy { get; set; }

        public long? UserId { get; set; }

        public long? CommercialPilotId { get; set; }

    }
}