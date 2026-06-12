namespace MEFOBASE.VehicleControlManager.AirTransportPilots.Dtos
{
    public class GetPilotApprovalRequestsForViewDto
    {
        public PilotApprovalRequestsDto PilotApprovalRequests { get; set; }

        public string ApproverUserName { get; set; }
        public string ApproverName { get; set; }
        public string SubmitterName { get; set; }
        public string SubmitterUserName { get; set; }

        public string AirTransportPilotName { get; set; }
        public string AirTransportPilotIDNumber { get; set; }

    }
}