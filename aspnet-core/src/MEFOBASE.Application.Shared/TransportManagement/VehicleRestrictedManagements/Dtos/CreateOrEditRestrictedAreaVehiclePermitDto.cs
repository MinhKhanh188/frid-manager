using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace MEFOBASE.TransportManagement.VehicleRestrictedManagements.Dtos
{
    public class CreateOrEditRestrictedAreaVehiclePermitDto : EntityDto<long?>
    {

        [Required]
        [StringLength(RestrictedAreaVehiclePermitConsts.MaxPermitNumberLength, MinimumLength = RestrictedAreaVehiclePermitConsts.MinPermitNumberLength)]
        public string PermitNumber { get; set; }

        [StringLength(RestrictedAreaVehiclePermitConsts.MaxOwnerOperatorLength, MinimumLength = RestrictedAreaVehiclePermitConsts.MinOwnerOperatorLength)]
        public string OwnerOperator { get; set; }

        [StringLength(RestrictedAreaVehiclePermitConsts.MaxPlateNumberLength, MinimumLength = RestrictedAreaVehiclePermitConsts.MinPlateNumberLength)]
        public string PlateNumber { get; set; }

        [StringLength(RestrictedAreaVehiclePermitConsts.MaxBrandModelLength, MinimumLength = RestrictedAreaVehiclePermitConsts.MinBrandModelLength)]
        public string BrandModel { get; set; }

        [StringLength(RestrictedAreaVehiclePermitConsts.MaxChassisNumberLength, MinimumLength = RestrictedAreaVehiclePermitConsts.MinChassisNumberLength)]
        public string ChassisNumber { get; set; }

        [StringLength(RestrictedAreaVehiclePermitConsts.MaxEngineNumberLength, MinimumLength = RestrictedAreaVehiclePermitConsts.MinEngineNumberLength)]
        public string EngineNumber { get; set; }

        [StringLength(RestrictedAreaVehiclePermitConsts.MaxColorLength, MinimumLength = RestrictedAreaVehiclePermitConsts.MinColorLength)]
        public string Color { get; set; }

        public int ManufactureYear { get; set; }

        [StringLength(RestrictedAreaVehiclePermitConsts.MaxUsagePurposeLength, MinimumLength = RestrictedAreaVehiclePermitConsts.MinUsagePurposeLength)]
        public string UsagePurpose { get; set; }

        [StringLength(RestrictedAreaVehiclePermitConsts.MaxPermittedTimeLength, MinimumLength = RestrictedAreaVehiclePermitConsts.MinPermittedTimeLength)]
        public string PermittedTime { get; set; }

        public DateTime IssueDate { get; set; }

        public DateTime ExpiryDate { get; set; }

        public string AdditionalConditions { get; set; }

        public int DocumentTypeId { get; set; }

        public int AirportId { get; set; }

        public int VehicleTypeId { get; set; }

        public int? RestrictedAreaId { get; set; }

        public int VehicleRestrictedManagementId { get; set; }

    }
}