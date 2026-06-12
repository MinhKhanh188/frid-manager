using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace MEFOBASE.TransportManagement.VehicleRestrictedManagements.Dtos
{
    public class GetVehicleOperationalEntryForEditOutput
    {
        public CreateOrEditVehicleOperationalEntryDto VehicleOperationalEntry { get; set; }

        public string VehicleRestrictedManagementVehicleName { get; set; }

    }
}