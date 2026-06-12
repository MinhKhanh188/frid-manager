using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace MEFOBASE.TransportManagement.Dtos
{
    public class CreateOrEditVehicleRestrictedManagementAreaDto : EntityDto<long?>
    {

        [Required]
        [StringLength(VehicleRestrictedManagementAreaConsts.MaxUsagePurposeLength, MinimumLength = VehicleRestrictedManagementAreaConsts.MinUsagePurposeLength)]
        public string UsagePurpose { get; set; }

        public DateTime EffectiveDate { get; set; }

        public DateTime ExpirationDate { get; set; }

        public int RestrictedAreaId { get; set; }

        public int VehicleRestrictedManagementId { get; set; }

    }
}