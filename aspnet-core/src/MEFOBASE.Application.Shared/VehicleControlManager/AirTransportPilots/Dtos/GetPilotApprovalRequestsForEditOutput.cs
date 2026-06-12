using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace MEFOBASE.VehicleControlManager.AirTransportPilots.Dtos
{
    public class GetPilotApprovalRequestsForEditOutput
    {
        public CreateOrEditPilotApprovalRequestsDto PilotApprovalRequests { get; set; }

        public string UserName { get; set; }

        public string AirTransportPilotName { get; set; }

    }
}