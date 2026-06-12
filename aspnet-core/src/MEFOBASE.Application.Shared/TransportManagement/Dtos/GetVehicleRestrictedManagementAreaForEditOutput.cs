using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace MEFOBASE.TransportManagement.Dtos
{
    public class GetVehicleRestrictedManagementAreaForEditOutput
    {
        public CreateOrEditVehicleRestrictedManagementAreaDto VehicleRestrictedManagementArea { get; set; }

        public string RestrictedAreaName { get; set; }

        public string VehicleRestrictedManagementVehicleName { get; set; }

    }
}