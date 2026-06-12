using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace MEFOBASE.TransportManagement.Aircrafts.Dtos
{
    public class CreateOrEditAircraftApprovalDto : EntityDto<long?>
    {

        [Required]
        [StringLength(AircraftApprovalConsts.MaxCodeLength, MinimumLength = AircraftApprovalConsts.MinCodeLength)]
        public string Code { get; set; }

        [Required]
        [StringLength(AircraftApprovalConsts.MaxNameLength, MinimumLength = AircraftApprovalConsts.MinNameLength)]
        public string Name { get; set; }

        public string Content { get; set; }

        //[Required]
        //[StringLength(AircraftApprovalConsts.MaxStatusLength, MinimumLength = AircraftApprovalConsts.MinStatusLength)]
        public string Status { get; set; }

        public int AircraftId { get; set; }

        public long SubmitterUserId { get; set; }

        public long ApproverUserId { get; set; }
        public string AircraftDocument { get; set; }

    }
}