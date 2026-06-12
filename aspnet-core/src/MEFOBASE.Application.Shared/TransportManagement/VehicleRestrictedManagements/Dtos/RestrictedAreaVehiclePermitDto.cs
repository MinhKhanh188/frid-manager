using System;
using Abp.Application.Services.Dto;

namespace MEFOBASE.TransportManagement.VehicleRestrictedManagements.Dtos
{
    public class RestrictedAreaVehiclePermitDto : EntityDto<long>
    {
        public string PermitNumber { get; set; }

        public string OwnerOperator { get; set; }

        public string PlateNumber { get; set; }

        public string BrandModel { get; set; }

        public string ChassisNumber { get; set; }

        public string EngineNumber { get; set; }

        public string Color { get; set; }

        public int ManufactureYear { get; set; }

        public string UsagePurpose { get; set; }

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