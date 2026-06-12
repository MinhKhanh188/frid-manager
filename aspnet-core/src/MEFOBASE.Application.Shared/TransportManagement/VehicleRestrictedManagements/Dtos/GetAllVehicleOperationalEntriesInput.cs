using Abp.Application.Services.Dto;
using System;

namespace MEFOBASE.TransportManagement.VehicleRestrictedManagements.Dtos
{
    public class GetAllVehicleOperationalEntriesInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string OperationalEntryNumberFilter { get; set; }

        public string IssuingPortAuthorityFilter { get; set; }

        public DateTime? MaxEffectiveDateFilter { get; set; }
        public DateTime? MinEffectiveDateFilter { get; set; }

        public DateTime? MaxExpiryDateFilter { get; set; }
        public DateTime? MinExpiryDateFilter { get; set; }

        public string OperatingUnitFilter { get; set; }

        public string VehicleRestrictedManagementVehicleNameFilter { get; set; }

    }
}