using Abp.Application.Services.Dto;
using System;

namespace MEFOBASE.TransportManagement.Dtos
{
    public class GetAllVehicleRestrictedManagementsForExcelInput
    {
        public string Filter { get; set; }

        public int[] RestrictedAreaFilter { get; set; }

        public int VehicleTypeFilter { get; set; }

        public string StatusFilter { get; set; }

    }
}