using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace MEFOBASE.TransportManagement.VehicleRestrictedManagements.Dtos
{
    public class GetVehicleOwnershipAndManagementUnitForEditOutput
    {
        public CreateOrEditVehicleOwnershipAndManagementUnitDto VehicleOwnershipAndManagementUnit { get; set; }

        public string CountryNameVi { get; set; }

    }
}