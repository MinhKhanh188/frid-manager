using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace MEFOBASE.TransportManagement.Dtos
{
    public class CreateOrEditVehicleRestrictedManagementDto : EntityDto<int?>
    {

        [Required]
        [StringLength(VehicleManagementConsts.MaxVehicleNameLength, MinimumLength = VehicleManagementConsts.MinVehicleNameLength)]
        public string VehicleName { get; set; }

        [Required]
        [StringLength(VehicleManagementConsts.MaxLicensePlateLength, MinimumLength = VehicleManagementConsts.MinLicensePlateLength)]
        public string LicensePlate { get; set; }


        [Required]
        [StringLength(VehicleManagementConsts.MaxManagingUnitLength, MinimumLength = VehicleManagementConsts.MinManagingUnitLength)]
        public string ManagingUnit { get; set; }


        public string AdditionalInformation { get; set; }

        [Required]
        [StringLength(VehicleManagementConsts.MaxStatusLength, MinimumLength = VehicleManagementConsts.MinStatusLength)]
        public string Status { get; set; }

        public int VehicleTypeId { get; set; }

        public int[] RestrictedAreaIds { get; set; }

    }
}