using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace MEFOBASE.TransportManagement.VehicleRestrictedManagements.Dtos
{
    public class CreateOrEditVehicleOwnershipAndManagementUnitDto : EntityDto<long?>
    {

        [Required]
        [StringLength(VehicleOwnershipAndManagementUnitConsts.MaxCategoryLength, MinimumLength = VehicleOwnershipAndManagementUnitConsts.MinCategoryLength)]
        public string Category { get; set; }

        [Required]
        [StringLength(VehicleOwnershipAndManagementUnitConsts.MaxNameLength, MinimumLength = VehicleOwnershipAndManagementUnitConsts.MinNameLength)]
        public string Name { get; set; }

        [StringLength(VehicleOwnershipAndManagementUnitConsts.MaxCityLength, MinimumLength = VehicleOwnershipAndManagementUnitConsts.MinCityLength)]
        public string City { get; set; }

        [StringLength(VehicleOwnershipAndManagementUnitConsts.MaxPostalCodeLength, MinimumLength = VehicleOwnershipAndManagementUnitConsts.MinPostalCodeLength)]
        public string PostalCode { get; set; }

        [StringLength(VehicleOwnershipAndManagementUnitConsts.MaxStateOrProvinceLength, MinimumLength = VehicleOwnershipAndManagementUnitConsts.MinStateOrProvinceLength)]
        public string StateOrProvince { get; set; }

        [StringLength(VehicleOwnershipAndManagementUnitConsts.MaxAddress1Length, MinimumLength = VehicleOwnershipAndManagementUnitConsts.MinAddress1Length)]
        public string Address1 { get; set; }

        [StringLength(VehicleOwnershipAndManagementUnitConsts.MaxAddress2Length, MinimumLength = VehicleOwnershipAndManagementUnitConsts.MinAddress2Length)]
        public string Address2 { get; set; }

        [StringLength(VehicleOwnershipAndManagementUnitConsts.MaxPhoneNumberLength, MinimumLength = VehicleOwnershipAndManagementUnitConsts.MinPhoneNumberLength)]
        public string PhoneNumber { get; set; }

        [StringLength(VehicleOwnershipAndManagementUnitConsts.MaxFaxNumberLength, MinimumLength = VehicleOwnershipAndManagementUnitConsts.MinFaxNumberLength)]
        public string FaxNumber { get; set; }

        [StringLength(VehicleOwnershipAndManagementUnitConsts.MaxEmailLength, MinimumLength = VehicleOwnershipAndManagementUnitConsts.MinEmailLength)]
        public string Email { get; set; }

        public DateTime EffectiveDate { get; set; }

        [Required]
        [StringLength(VehicleOwnershipAndManagementUnitConsts.MaxStatusLength, MinimumLength = VehicleOwnershipAndManagementUnitConsts.MinStatusLength)]
        public string Status { get; set; }

        public int? CountryId { get; set; }

    }
}