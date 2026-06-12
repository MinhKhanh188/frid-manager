using Abp.Application.Services.Dto;
using System;

namespace MEFOBASE.VehicleControlManager.AirTransportPilots.Dtos
{
    public class GetAllPilotApprovalRequestsForExcelInput
    {
        public string Filter { get; set; }

        public string RequestCodeFilter { get; set; }

        public string RequestTitleFilter { get; set; }

        public string RequestContentFilter { get; set; }

        public string SubmittedByFilter { get; set; }

        public int? UserIdFilter { get; set; }
        public int? CreatorUserIdFilter { get; set; }
        public DateTime? MinCreationTimeFilter { get; set; }
        public DateTime? MaxCreationTimeFilter { get; set; }

        public string AirTransportPilotNameFilter { get; set; }
        public string Sorting { get; set; }
        public string StatusFilter { get; set; }


    }
}