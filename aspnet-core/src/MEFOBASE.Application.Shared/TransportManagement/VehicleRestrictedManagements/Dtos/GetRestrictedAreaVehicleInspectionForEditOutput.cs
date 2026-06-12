using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace MEFOBASE.TransportManagement.VehicleRestrictedManagements.Dtos
{
    public class GetRestrictedAreaVehicleInspectionForEditOutput
    {
        public CreateOrEditRestrictedAreaVehicleInspectionDto RestrictedAreaVehicleInspection { get; set; }

        public string DocumentTypeDisplayNameVi { get; set; }

        public string VehicleRestrictedManagementVehicleName { get; set; }

    }
}