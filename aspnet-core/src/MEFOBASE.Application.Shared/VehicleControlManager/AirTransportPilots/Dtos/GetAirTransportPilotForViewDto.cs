using MEFOBASE.VehicleControlManager.AirTransportPilots.Dtos;
using MEFOBASE.VehicleControlManager.CommercialPilots.Dtos;

namespace MEFOBASE.VehicleControlManager.Dtos
{
    public class GetAirTransportPilotForViewDto
    {
        public AirTransportPilotDto AirTransportPilot { get; set; }

        public string CountryNameVi { get; set; }
        public bool IsAllStatus { get; set; }

    }
}