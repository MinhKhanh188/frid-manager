using System.Collections.Generic;

namespace MEFOBASE.TransportManagement.Dtos
{
    public class GetVehicleRestrictedManagementForViewDto
    {
        public VehicleRestrictedManagementDto VehicleManagement { get; set; }

        public string VehicleTypeName { get; set; }


        public List<VehicleRestrictedAreas> VehicleRestrictedArea { get; set; }

    }


    public class VehicleRestrictedAreas
    {
        public int RestrictedAreaId { get; set; }
        public string RestrictedAreaName { get; set; }
    }

}