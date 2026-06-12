using Abp.Application.Services.Dto;
using System;

namespace MEFOBASE.TransportManagement.VehicleRestrictedManagements.Dtos
{
    public class GetAllRestrictedAreaActivityLicensesInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string LicenseNumberFilter { get; set; }

        public string IssuingAuthorityFilter { get; set; }

        public string LicensedEntityNameFilter { get; set; }

        public string EnterpriseCodeFilter { get; set; }

        public string ContactAddressFilter { get; set; }

        public string ActivityTypeFilter { get; set; }

        public string PermittedTimeFilter { get; set; }

        public string SecuritySafetyRequirementsFilter { get; set; }

        public string ValidityPeriodFilter { get; set; }

        public DateTime? MaxIssueDateFilter { get; set; }
        public DateTime? MinIssueDateFilter { get; set; }

        public DateTime? MaxExpiryDateFilter { get; set; }
        public DateTime? MinExpiryDateFilter { get; set; }

        public string DocumentTypeDisplayNameViFilter { get; set; }

        public string VehicleRestrictedManagementVehicleNameFilter { get; set; }

        public string RestrictedAreaNameFilter { get; set; }

    }
}