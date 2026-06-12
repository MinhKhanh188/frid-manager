using Abp.Application.Services.Dto;
using System;

namespace MEFOBASE.TransportManagement.VehicleRestrictedManagements.Dtos
{
    public class GetAllAviationTechnicalCertificatesInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string CertificateNumberFilter { get; set; }

        public string IssuingAuthorityFilter { get; set; }

        public string ApplicantNameFilter { get; set; }

        public string ApplicantAddressFilter { get; set; }

        public string EquipmentTypeCodeFilter { get; set; }

        public string UsagePurposeFilter { get; set; }

        public string OriginFilter { get; set; }

        public string ManufacturerFilter { get; set; }

        public string AppliedStandardsFilter { get; set; }

        public string CapacityFilter { get; set; }

        public string DimensionsFilter { get; set; }

        public string WeightFilter { get; set; }

        public string ValidityPeriodFilter { get; set; }

        public DateTime? MaxIssueDateFilter { get; set; }
        public DateTime? MinIssueDateFilter { get; set; }

        public DateTime? MaxExpiryDateFilter { get; set; }
        public DateTime? MinExpiryDateFilter { get; set; }

        public string DocumentTypeDisplayNameEnFilter { get; set; }

        public string VehicleRestrictedManagementVehicleNameFilter { get; set; }

    }
}