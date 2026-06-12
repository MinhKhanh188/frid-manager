using System;
using Abp.Application.Services.Dto;

namespace MEFOBASE.TransportManagement.VehicleRestrictedManagements.Dtos
{
    public class RestrictedAreaVehicleInspectionDto : EntityDto<long>
    {
        public string CertificateNumber { get; set; }

        public string ChassisNumber { get; set; }

        public string EngineNumber { get; set; }

        public string Brand { get; set; }

        public string VehicleType { get; set; }

        public string Color { get; set; }

        public int YearOfManufacture { get; set; }

        public string PlaceOfManufacture { get; set; }

        public decimal VehicleWeight { get; set; }

        public decimal PermittedCargoWeight { get; set; }

        public int MaxPassengers { get; set; }

        public string OverallDimensions { get; set; }

        public string TireSize { get; set; }

        public string ValidityPeriod { get; set; }

        public string InspectionCycle { get; set; }

        public DateTime IssueDate { get; set; }

        public DateTime ExpiryDate { get; set; }

        public string InspectionCenter { get; set; }

        public int DocumentTypeId { get; set; }

        public int VehicleRestrictedManagementId { get; set; }

    }
}