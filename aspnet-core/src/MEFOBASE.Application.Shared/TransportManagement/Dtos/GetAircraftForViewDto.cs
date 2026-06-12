namespace MEFOBASE.TransportManagement.Dtos
{
    public class GetAircraftForViewDto
    {
        public AircraftDto Aircraft { get; set; }

        public string AircraftTypeAircraftTypeName { get; set; }

        public string ExploitationTypeNameVi { get; set; }

        public string AirlineName { get; set; }
        public bool IsAllStatus { get; set; }

    }
}