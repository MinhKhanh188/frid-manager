namespace MEFOBASE.VehicleControlManager.CommercialPilots.Dtos
{
    public class GetCommercialPilotApprovalForViewDto
    {
        public CommercialPilotApprovalDto CommercialPilotApproval { get; set; }

        public string ApproverUserName { get; set; }
        public string ApproverName { get; set; }
        public string SubmitterName { get; set; }
        public string SubmitterUserName { get; set; }

        public string CommercialPilotName { get; set; }
        public string CommercialPilotIDNumber { get; set; }

    }
}