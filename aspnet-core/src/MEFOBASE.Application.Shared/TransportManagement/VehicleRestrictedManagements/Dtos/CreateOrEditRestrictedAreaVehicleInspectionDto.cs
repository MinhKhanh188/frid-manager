using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace MEFOBASE.TransportManagement.VehicleRestrictedManagements.Dtos
{
    public class CreateOrEditRestrictedAreaVehicleInspectionDto : EntityDto<long?>
    {

        [Required]
        [StringLength(RestrictedAreaVehicleInspectionConsts.MaxCertificateNumberLength, MinimumLength = RestrictedAreaVehicleInspectionConsts.MinCertificateNumberLength)]
        public string CertificateNumber { get; set; }

        [StringLength(RestrictedAreaVehicleInspectionConsts.MaxChassisNumberLength, MinimumLength = RestrictedAreaVehicleInspectionConsts.MinChassisNumberLength)]
        public string ChassisNumber { get; set; }

        [StringLength(RestrictedAreaVehicleInspectionConsts.MaxEngineNumberLength, MinimumLength = RestrictedAreaVehicleInspectionConsts.MinEngineNumberLength)]
        public string EngineNumber { get; set; }

        [StringLength(RestrictedAreaVehicleInspectionConsts.MaxBrandLength, MinimumLength = RestrictedAreaVehicleInspectionConsts.MinBrandLength)]
        public string Brand { get; set; }

        [StringLength(RestrictedAreaVehicleInspectionConsts.MaxVehicleTypeLength, MinimumLength = RestrictedAreaVehicleInspectionConsts.MinVehicleTypeLength)]
        public string VehicleType { get; set; }

        [StringLength(RestrictedAreaVehicleInspectionConsts.MaxColorLength, MinimumLength = RestrictedAreaVehicleInspectionConsts.MinColorLength)]
        public string Color { get; set; }

        public int YearOfManufacture { get; set; }

        [StringLength(RestrictedAreaVehicleInspectionConsts.MaxPlaceOfManufactureLength, MinimumLength = RestrictedAreaVehicleInspectionConsts.MinPlaceOfManufactureLength)]
        public string PlaceOfManufacture { get; set; }

        public decimal VehicleWeight { get; set; }

        public decimal PermittedCargoWeight { get; set; }

        public int MaxPassengers { get; set; }

        [StringLength(RestrictedAreaVehicleInspectionConsts.MaxOverallDimensionsLength, MinimumLength = RestrictedAreaVehicleInspectionConsts.MinOverallDimensionsLength)]
        public string OverallDimensions { get; set; }

        [StringLength(RestrictedAreaVehicleInspectionConsts.MaxTireSizeLength, MinimumLength = RestrictedAreaVehicleInspectionConsts.MinTireSizeLength)]
        public string TireSize { get; set; }

        [StringLength(RestrictedAreaVehicleInspectionConsts.MaxValidityPeriodLength, MinimumLength = RestrictedAreaVehicleInspectionConsts.MinValidityPeriodLength)]
        public string ValidityPeriod { get; set; }

        [StringLength(RestrictedAreaVehicleInspectionConsts.MaxInspectionCycleLength, MinimumLength = RestrictedAreaVehicleInspectionConsts.MinInspectionCycleLength)]
        public string InspectionCycle { get; set; }

        public DateTime IssueDate { get; set; }

        public DateTime ExpiryDate { get; set; }

        [StringLength(RestrictedAreaVehicleInspectionConsts.MaxInspectionCenterLength, MinimumLength = RestrictedAreaVehicleInspectionConsts.MinInspectionCenterLength)]
        public string InspectionCenter { get; set; }

        public int DocumentTypeId { get; set; }

        public int VehicleRestrictedManagementId { get; set; }

    }
}