using Abp.Application.Services.Dto;
using System;

namespace MEFOBASE.TransportManagement.VehicleRestrictedManagements.Dtos
{
    public class GetAllVehicleOperationalEntriesByVehicleIdInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public int VehicleRestrictedManagementId { get; set; }

    }
}