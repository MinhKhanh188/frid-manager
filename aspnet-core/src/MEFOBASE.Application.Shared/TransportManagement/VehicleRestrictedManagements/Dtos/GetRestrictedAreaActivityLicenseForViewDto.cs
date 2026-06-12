namespace MEFOBASE.TransportManagement.VehicleRestrictedManagements.Dtos
{
    public class GetRestrictedAreaActivityLicenseForViewDto
    {
        public RestrictedAreaActivityLicenseDto RestrictedAreaActivityLicense { get; set; }

        public string DocumentTypeDisplayNameVi { get; set; }

        public string VehicleRestrictedManagementVehicleName { get; set; }

        public string RestrictedAreaName { get; set; }

    }
}