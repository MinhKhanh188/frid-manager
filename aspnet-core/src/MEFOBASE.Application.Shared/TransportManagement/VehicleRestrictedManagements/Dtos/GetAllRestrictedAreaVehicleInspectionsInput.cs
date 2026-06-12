using Abp.Application.Services.Dto;
using System;

namespace MEFOBASE.TransportManagement.VehicleRestrictedManagements.Dtos
{
    public class GetAllRestrictedAreaVehicleInspectionsInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string CertificateNumberFilter { get; set; }

        public string ChassisNumberFilter { get; set; }

        public string EngineNumberFilter { get; set; }

        public string BrandFilter { get; set; }

        public string VehicleTypeFilter { get; set; }

        public string ColorFilter { get; set; }

        public int? MaxYearOfManufactureFilter { get; set; }
        public int? MinYearOfManufactureFilter { get; set; }

        public string PlaceOfManufactureFilter { get; set; }

        public decimal? MaxVehicleWeightFilter { get; set; }
        public decimal? MinVehicleWeightFilter { get; set; }

        public decimal? MaxPermittedCargoWeightFilter { get; set; }
        public decimal? MinPermittedCargoWeightFilter { get; set; }

        public int? MaxMaxPassengersFilter { get; set; }
        public int? MinMaxPassengersFilter { get; set; }

        public string OverallDimensionsFilter { get; set; }

        public string TireSizeFilter { get; set; }

        public string ValidityPeriodFilter { get; set; }

        public string InspectionCycleFilter { get; set; }

        public DateTime? MaxIssueDateFilter { get; set; }
        public DateTime? MinIssueDateFilter { get; set; }

        public DateTime? MaxExpiryDateFilter { get; set; }
        public DateTime? MinExpiryDateFilter { get; set; }

        public string InspectionCenterFilter { get; set; }

        public string DocumentTypeDisplayNameViFilter { get; set; }

        public string VehicleRestrictedManagementVehicleNameFilter { get; set; }

    }
}