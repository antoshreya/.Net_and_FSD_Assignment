using TravelDesk.Models;

namespace TravelDesk.Providers
{
    public class InternalHotelProvider : IHotelBookingProvider
    {
        private static int reservationCounter = 1000;

        public string ProviderName => "Internal Hotel Provider";

        public BookingResponse Book(BookingRequest request)
        {
            Console.WriteLine("\n[INTERNAL PROVIDER]");
            Console.WriteLine("Processing hotel booking...");

            if (request.HotelCode != "H101" &&
                request.HotelCode != "H102")
            {
                return new BookingResponse(
                    false,
                    "",
                    0m,
                    "Hotel not found.");
            }

            reservationCounter++;

            string reference = "INT-" + reservationCounter;

            return new BookingResponse(
                true,
                reference,
                request.TotalAmountInINR,
                "Hotel booked successfully using internal provider.");
        }
    }
}