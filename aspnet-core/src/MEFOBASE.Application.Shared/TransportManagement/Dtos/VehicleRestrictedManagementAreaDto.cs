using System;
using Abp.Application.Services.Dto;

namespace MEFOBASE.TransportManagement.Dtos
{
    public class VehicleRestrictedManagementAreaDto : EntityDto<long>
    {
        public string UsagePurpose { get; set; }

        public DateTime EffectiveDate { get; set; }

        public DateTime ExpirationDate { get; set; }

        public int RestrictedAreaId { get; set; }

        public int VehicleRestrictedManagementId { get; set; }

    }
}