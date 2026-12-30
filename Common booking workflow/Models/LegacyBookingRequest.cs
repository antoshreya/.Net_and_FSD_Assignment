namespace TravelDesk.Models
{
    public class LegacyBookingRequest
    {
        public string CustomerReference { get; set; }
        public string PropertyReference { get; set; }
        public string ArrivalDate { get; set; }
        public string DepartureDate { get; set; }
        public string RoomClass { get; set; }
        public int Charge { get; set; }

        public LegacyBookingRequest(
            string customerReference,
            string propertyReference,
            string arrivalDate,
            string departureDate,
            string roomClass,
            int charge)
        {
            CustomerReference = customerReference;
            PropertyReference = propertyReference;
            ArrivalDate = arrivalDate;
            DepartureDate = departureDate;
            RoomClass = roomClass;
            Charge = charge;
        }
    }
}