using System;
using Abp.Application.Services.Dto;

namespace MEFOBASE.TransportManagement.VehicleRestrictedManagements.Dtos
{
    public class VehicleOperationalEntryDto : EntityDto<long>
    {
        public string OperationalEntryNumber { get; set; }

        public string IssuingPortAuthority { get; set; }

        public DateTime EffectiveDate { get; set; }

        public DateTime ExpiryDate { get; set; }

        public string OperatingUnit { get; set; }

        public int VehicleRestrictedManagementId { get; set; }

    }
}