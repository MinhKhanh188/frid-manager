using System;
using Abp.Application.Services.Dto;

namespace MEFOBASE.TransportManagement.VehicleRestrictedManagements.Dtos
{
    public class RestrictedAreaActivityLicenseDto : EntityDto<long>
    {
        public string LicenseNumber { get; set; }

        public string IssuingAuthority { get; set; }

        public string LicensedEntityName { get; set; }

        public string EnterpriseCode { get; set; }

        public string ContactAddress { get; set; }

        public string ActivityType { get; set; }

        public string PermittedTime { get; set; }

        public string SecuritySafetyRequirements { get; set; }

        public string ValidityPeriod { get; set; }

        public DateTime IssueDate { get; set; }

        public DateTime ExpiryDate { get; set; }

        public int DocumentTypeId { get; set; }

        public int VehicleRestrictedManagementId { get; set; }

        public int RestrictedAreaId { get; set; }

    }
}