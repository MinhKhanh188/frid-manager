namespace MEFOBASE.TransportManagement.Dtos
{
    public class GetVehicleRestrictedManagementAreaForViewDto
    {
        public VehicleRestrictedManagementAreaDto VehicleRestrictedManagementArea { get; set; }

        public string RestrictedAreaName { get; set; }

        public string VehicleRestrictedManagementVehicleName { get; set; }

    }
}