namespace MEFOBASE.TransportManagement.VehicleRestrictedManagements.Dtos
{
    public class GetRestrictedAreaVehiclePermitForViewDto
    {
        public RestrictedAreaVehiclePermitDto RestrictedAreaVehiclePermit { get; set; }

        public string DocumentTypeDisplayNameEn { get; set; }

        public string AirportName { get; set; }

        public string VehicleTypeNameVi { get; set; }

        public string RestrictedAreaName { get; set; }

        public string VehicleRestrictedManagementVehicleName { get; set; }

    }
}