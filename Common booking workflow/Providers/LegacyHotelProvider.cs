using TravelDesk.Models;
using System.Globalization;

namespace TravelDesk.Providers
{
    public class LegacyHotelProvider
    {
        private static int confirmationCounter = 2000;

        public LegacyBookingResponse MakeReservation(
            LegacyBookingRequest request)
        {
            Console.WriteLine("\n[LEGACY PROVIDER - RECEIVED REQUEST]");
            Console.WriteLine($"Customer Reference: {request.CustomerReference}");
            Console.WriteLine($"Property Reference: {request.PropertyReference}");
            Console.WriteLine($"Arrival Date: {request.ArrivalDate}");
            Console.WriteLine($"Departure Date: {request.DepartureDate}");
            Console.WriteLine($"Room Class: {request.RoomClass}");
            Console.WriteLine($"Charge: {request.Charge} paise");

            bool validDates =
                DateTime.TryParseExact(
                    request.ArrivalDate,
                    "yyyyMMdd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out _) &&
                DateTime.TryParseExact(
                    request.DepartureDate,
                    "yyyyMMdd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out _);

            if (string.IsNullOrWhiteSpace(request.CustomerReference) ||
                (request.PropertyReference != "H101" &&
                 request.PropertyReference != "H102") ||
                !validDates ||
                (request.RoomClass != "STD" &&
                 request.RoomClass != "DLX") ||
                request.Charge <= 0)
            {
                return new LegacyBookingResponse(2, "", 0);
            }

            if (request.PropertyReference == "H102")
            {
                return new LegacyBookingResponse(1, "", 0);
            }

            confirmationCounter++;

            string confirmationNumber = "LEG-" + confirmationCounter;

            return new LegacyBookingResponse(
                0,
                confirmationNumber,
                request.Charge);
        }
    }
}