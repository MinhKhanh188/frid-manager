using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace MEFOBASE.TransportManagement.VehicleRestrictedManagements.Dtos
{
    public class GetRestrictedAreaActivityLicenseForEditOutput
    {
        public CreateOrEditRestrictedAreaActivityLicenseDto RestrictedAreaActivityLicense { get; set; }

        public string DocumentTypeDisplayNameVi { get; set; }

        public string VehicleRestrictedManagementVehicleName { get; set; }

        public string RestrictedAreaName { get; set; }

    }
}