namespace MEFOBASE.TransportManagement.Aircrafts.Dtos
{
    public class GetAircraftApprovalForViewDto
    {
        public AircraftApprovalDto AircraftApproval { get; set; }

        public string AircraftRegNo { get; set; }

        public string SubmitterUserName { get; set; }

        public string ApproverUserName { get; set; }

    }
}