namespace MEFOBASE.TransportManagement.VehicleRestrictedManagements.Dtos
{
    public class GetAviationTechnicalCertificateForViewDto
    {
        public AviationTechnicalCertificateDto AviationTechnicalCertificate { get; set; }

        public string DocumentTypeDisplayNameEn { get; set; }

        public string VehicleRestrictedManagementVehicleName { get; set; }

    }
}