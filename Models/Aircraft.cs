
namespace MilitaryAirfieldApp.Models
{
    public class Aircraft
    {
        public int AircraftID { get; set; }
        public string AircraftNumber { get; set; } = "";
        public string AircraftModel { get; set; } = "";
        public decimal TakeoffWeight { get; set; }
        public int MaxSpeed { get; set; }
    }
}
