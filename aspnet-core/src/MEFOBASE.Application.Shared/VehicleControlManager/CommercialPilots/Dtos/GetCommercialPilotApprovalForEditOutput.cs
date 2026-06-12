using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace MEFOBASE.VehicleControlManager.CommercialPilots.Dtos
{
    public class GetCommercialPilotApprovalForEditOutput
    {
        public CreateOrEditCommercialPilotApprovalDto CommercialPilotApproval { get; set; }

        public string UserName { get; set; }

        public string CommercialPilotName { get; set; }

    }
}