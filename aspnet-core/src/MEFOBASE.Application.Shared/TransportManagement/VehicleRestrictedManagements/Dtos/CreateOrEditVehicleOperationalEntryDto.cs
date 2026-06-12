using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace MEFOBASE.TransportManagement.VehicleRestrictedManagements.Dtos
{
    public class CreateOrEditVehicleOperationalEntryDto : EntityDto<long?>
    {

        [Required]
        [StringLength(VehicleOperationalEntryConsts.MaxOperationalEntryNumberLength, MinimumLength = VehicleOperationalEntryConsts.MinOperationalEntryNumberLength)]
        public string OperationalEntryNumber { get; set; }

        [Required]
        [StringLength(VehicleOperationalEntryConsts.MaxIssuingPortAuthorityLength, MinimumLength = VehicleOperationalEntryConsts.MinIssuingPortAuthorityLength)]
        public string IssuingPortAuthority { get; set; }

        public DateTime EffectiveDate { get; set; }

        public DateTime ExpiryDate { get; set; }

        [StringLength(VehicleOperationalEntryConsts.MaxOperatingUnitLength, MinimumLength = VehicleOperationalEntryConsts.MinOperatingUnitLength)]
        public string OperatingUnit { get; set; }

        public int VehicleRestrictedManagementId { get; set; }

    }
}