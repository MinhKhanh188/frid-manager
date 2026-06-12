using System;
using Abp.Application.Services.Dto;

namespace MEFOBASE.TransportManagement.VehicleRestrictedManagements.Dtos
{
    public class AviationTechnicalCertificateDto : EntityDto<long>
    {
        public string CertificateNumber { get; set; }

        public string IssuingAuthority { get; set; }

        public string ApplicantName { get; set; }

        public string ApplicantAddress { get; set; }

        public string EquipmentTypeCode { get; set; }

        public string UsagePurpose { get; set; }

        public string Origin { get; set; }

        public string Manufacturer { get; set; }

        public string AppliedStandards { get; set; }

        public string Capacity { get; set; }

        public string Dimensions { get; set; }

        public string Weight { get; set; }

        public string ValidityPeriod { get; set; }

        public DateTime IssueDate { get; set; }

        public DateTime ExpiryDate { get; set; }

        public int DocumentTypeId { get; set; }

        public int VehicleRestrictedManagementId { get; set; }

    }
}