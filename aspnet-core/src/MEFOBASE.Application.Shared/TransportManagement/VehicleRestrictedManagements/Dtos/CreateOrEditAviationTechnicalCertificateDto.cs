using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace MEFOBASE.TransportManagement.VehicleRestrictedManagements.Dtos
{
    public class CreateOrEditAviationTechnicalCertificateDto : EntityDto<long?>
    {

        [Required]
        [StringLength(AviationTechnicalCertificateConsts.MaxCertificateNumberLength, MinimumLength = AviationTechnicalCertificateConsts.MinCertificateNumberLength)]
        public string CertificateNumber { get; set; }

        [StringLength(AviationTechnicalCertificateConsts.MaxIssuingAuthorityLength, MinimumLength = AviationTechnicalCertificateConsts.MinIssuingAuthorityLength)]
        public string IssuingAuthority { get; set; }

        [StringLength(AviationTechnicalCertificateConsts.MaxApplicantNameLength, MinimumLength = AviationTechnicalCertificateConsts.MinApplicantNameLength)]
        public string ApplicantName { get; set; }

        [StringLength(AviationTechnicalCertificateConsts.MaxApplicantAddressLength, MinimumLength = AviationTechnicalCertificateConsts.MinApplicantAddressLength)]
        public string ApplicantAddress { get; set; }

        [StringLength(AviationTechnicalCertificateConsts.MaxEquipmentTypeCodeLength, MinimumLength = AviationTechnicalCertificateConsts.MinEquipmentTypeCodeLength)]
        public string EquipmentTypeCode { get; set; }

        [StringLength(AviationTechnicalCertificateConsts.MaxUsagePurposeLength, MinimumLength = AviationTechnicalCertificateConsts.MinUsagePurposeLength)]
        public string UsagePurpose { get; set; }

        [StringLength(AviationTechnicalCertificateConsts.MaxOriginLength, MinimumLength = AviationTechnicalCertificateConsts.MinOriginLength)]
        public string Origin { get; set; }

        [StringLength(AviationTechnicalCertificateConsts.MaxManufacturerLength, MinimumLength = AviationTechnicalCertificateConsts.MinManufacturerLength)]
        public string Manufacturer { get; set; }

        [StringLength(AviationTechnicalCertificateConsts.MaxAppliedStandardsLength, MinimumLength = AviationTechnicalCertificateConsts.MinAppliedStandardsLength)]
        public string AppliedStandards { get; set; }

        [StringLength(AviationTechnicalCertificateConsts.MaxCapacityLength, MinimumLength = AviationTechnicalCertificateConsts.MinCapacityLength)]
        public string Capacity { get; set; }

        [StringLength(AviationTechnicalCertificateConsts.MaxDimensionsLength, MinimumLength = AviationTechnicalCertificateConsts.MinDimensionsLength)]
        public string Dimensions { get; set; }

        [StringLength(AviationTechnicalCertificateConsts.MaxWeightLength, MinimumLength = AviationTechnicalCertificateConsts.MinWeightLength)]
        public string Weight { get; set; }

        [StringLength(AviationTechnicalCertificateConsts.MaxValidityPeriodLength, MinimumLength = AviationTechnicalCertificateConsts.MinValidityPeriodLength)]
        public string ValidityPeriod { get; set; }

        public DateTime IssueDate { get; set; }

        public DateTime ExpiryDate { get; set; }

        public int DocumentTypeId { get; set; }

        public int VehicleRestrictedManagementId { get; set; }

    }
}