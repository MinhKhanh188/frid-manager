using System;
using Abp.Application.Services.Dto;

namespace MEFOBASE.TransportManagement.Dtos
{
    public class VehicleRestrictedManagementDto : EntityDto
    {
        public string VehicleName { get; set; }

        public string LicensePlate { get; set; }

        public string ManagingUnit { get; set; }

        public string AdditionalInformation { get; set; }

        public string Status { get; set; }

        public int VehicleTypeId { get; set; }


    }
}