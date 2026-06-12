using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace MEFOBASE.TransportManagement.VehicleRestrictedManagements.Dtos
{
    public class GetRestrictedAreaVehiclePermitForEditOutput
    {
        public CreateOrEditRestrictedAreaVehiclePermitDto RestrictedAreaVehiclePermit { get; set; }

        public string DocumentTypeDisplayNameEn { get; set; }

        public string AirportName { get; set; }

        public string VehicleTypeNameVi { get; set; }

        public string RestrictedAreaName { get; set; }

        public string VehicleRestrictedManagementVehicleName { get; set; }

    }
}