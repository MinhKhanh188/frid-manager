using Abp.Application.Services.Dto;
using System;

namespace MEFOBASE.TransportManagement.VehicleRestrictedManagements.Dtos
{
    public class GetAllRestrictedAreaVehiclePermMEFOBASEInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string PermitNumberFilter { get; set; }

        public string OwnerOperatorFilter { get; set; }

        public string PlateNumberFilter { get; set; }

        public string BrandModelFilter { get; set; }

        public string ChassisNumberFilter { get; set; }

        public string EngineNumberFilter { get; set; }

        public string ColorFilter { get; set; }

        public int? MaxManufactureYearFilter { get; set; }
        public int? MinManufactureYearFilter { get; set; }

        public string UsagePurposeFilter { get; set; }

        public string PermittedTimeFilter { get; set; }

        public DateTime? MaxIssueDateFilter { get; set; }
        public DateTime? MinIssueDateFilter { get; set; }

        public DateTime? MaxExpiryDateFilter { get; set; }
        public DateTime? MinExpiryDateFilter { get; set; }

        public string AdditionalConditionsFilter { get; set; }

        public string DocumentTypeDisplayNameEnFilter { get; set; }

        public string AirportNameFilter { get; set; }

        public string VehicleTypeNameViFilter { get; set; }

        public string RestrictedAreaNameFilter { get; set; }

        public string VehicleRestrictedManagementVehicleNameFilter { get; set; }

    }
}