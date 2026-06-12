using Abp.Application.Services.Dto;
using System;

namespace MEFOBASE.TransportManagement.Dtos
{
    public class GetAllVehicleRestrictedManagementAreasInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string UsagePurposeFilter { get; set; }

        public DateTime? MaxEffectiveDateFilter { get; set; }
        public DateTime? MinEffectiveDateFilter { get; set; }

        public DateTime? MaxExpirationDateFilter { get; set; }
        public DateTime? MinExpirationDateFilter { get; set; }

        public string RestrictedAreaNameFilter { get; set; }

        public string VehicleRestrictedManagementVehicleNameFilter { get; set; }

    }
}