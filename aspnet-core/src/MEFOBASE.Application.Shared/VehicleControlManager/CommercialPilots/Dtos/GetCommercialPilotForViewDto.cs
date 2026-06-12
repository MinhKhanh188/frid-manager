using MEFOBASE.VehicleControlManager.AirTransportPilots.Dtos;
using MEFOBASE.VehicleControlManager.Dtos;

namespace MEFOBASE.VehicleControlManager.CommercialPilots.Dtos
{
    public class GetCommercialPilotForViewDto
    {
        public CommercialPilotDto CommercialPilot { get; set; }

        public string CountryNameVi { get; set; }
        public bool IsAllStatus { get; set; }

    }
}