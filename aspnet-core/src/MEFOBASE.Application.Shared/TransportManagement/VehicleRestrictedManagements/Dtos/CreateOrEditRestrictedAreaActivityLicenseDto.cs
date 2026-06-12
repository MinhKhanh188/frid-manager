using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace MEFOBASE.TransportManagement.VehicleRestrictedManagements.Dtos
{
    public class CreateOrEditRestrictedAreaActivityLicenseDto : EntityDto<long?>
    {

        [Required]
        [StringLength(RestrictedAreaActivityLicenseConsts.MaxLicenseNumberLength, MinimumLength = RestrictedAreaActivityLicenseConsts.MinLicenseNumberLength)]
        public string LicenseNumber { get; set; }

        [StringLength(RestrictedAreaActivityLicenseConsts.MaxIssuingAuthorityLength, MinimumLength = RestrictedAreaActivityLicenseConsts.MinIssuingAuthorityLength)]
        public string IssuingAuthority { get; set; }

        [StringLength(RestrictedAreaActivityLicenseConsts.MaxLicensedEntityNameLength, MinimumLength = RestrictedAreaActivityLicenseConsts.MinLicensedEntityNameLength)]
        public string LicensedEntityName { get; set; }

        [StringLength(RestrictedAreaActivityLicenseConsts.MaxEnterpriseCodeLength, MinimumLength = RestrictedAreaActivityLicenseConsts.MinEnterpriseCodeLength)]
        public string EnterpriseCode { get; set; }

        [StringLength(RestrictedAreaActivityLicenseConsts.MaxContactAddressLength, MinimumLength = RestrictedAreaActivityLicenseConsts.MinContactAddressLength)]
        public string ContactAddress { get; set; }

        [StringLength(RestrictedAreaActivityLicenseConsts.MaxActivityTypeLength, MinimumLength = RestrictedAreaActivityLicenseConsts.MinActivityTypeLength)]
        public string ActivityType { get; set; }

        [StringLength(RestrictedAreaActivityLicenseConsts.MaxPermittedTimeLength, MinimumLength = RestrictedAreaActivityLicenseConsts.MinPermittedTimeLength)]
        public string PermittedTime { get; set; }

        [StringLength(RestrictedAreaActivityLicenseConsts.MaxSecuritySafetyRequirementsLength, MinimumLength = RestrictedAreaActivityLicenseConsts.MinSecuritySafetyRequirementsLength)]
        public string SecuritySafetyRequirements { get; set; }

        [StringLength(RestrictedAreaActivityLicenseConsts.MaxValidityPeriodLength, MinimumLength = RestrictedAreaActivityLicenseConsts.MinValidityPeriodLength)]
        public string ValidityPeriod { get; set; }

        public DateTime IssueDate { get; set; }

        public DateTime ExpiryDate { get; set; }

        public int DocumentTypeId { get; set; }

        public int VehicleRestrictedManagementId { get; set; }

        public int RestrictedAreaId { get; set; }

    }
}