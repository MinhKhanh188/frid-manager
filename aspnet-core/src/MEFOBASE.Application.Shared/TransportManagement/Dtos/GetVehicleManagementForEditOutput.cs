using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace MEFOBASE.TransportManagement.Dtos
{
    public class GetVehicleManagementForEditOutput
    {
        public CreateOrEditVehicleRestrictedManagementDto VehicleManagement { get; set; }

        public string VehicleTypeNameVi { get; set; }

        public string VehicleRestrictedAreaVehicleName { get; set; }

    }
}