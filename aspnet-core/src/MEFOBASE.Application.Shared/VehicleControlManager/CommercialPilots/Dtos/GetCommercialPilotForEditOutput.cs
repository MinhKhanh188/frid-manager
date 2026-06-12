using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace MEFOBASE.VehicleControlManager.CommercialPilots.Dtos
{
    public class GetCommercialPilotForEditOutput
    {
        public CreateOrEditCommercialPilotDto CommercialPilot { get; set; }

        public string CountryNameVi { get; set; }

    }
}