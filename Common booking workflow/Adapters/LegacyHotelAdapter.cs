using System.Globalization;
using TravelDesk.Models;
using TravelDesk.Providers;

namespace TravelDesk.Adapters
{
    public class LegacyHotelAdapter : IHotelBookingProvider
    {
        private readonly LegacyHotelProvider legacyProvider;

        public string ProviderName => "Legacy Hotel Provider";

        public LegacyHotelAdapter(LegacyHotelProvider legacyProvider)
        {
            this.legacyProvider = legacyProvider;
        }

        public BookingResponse Book(BookingRequest request)
        {
            // Convert application date into DateTime.
            DateTime checkInDate = DateTime.ParseExact(
                request.CheckInDate,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture);

            // Calculate checkout date.
            DateTime checkOutDate =
                checkInDate.AddDays(request.NumberOfNights);

            // Convert date formats.
            string arrivalDate =
                checkInDate.ToString("yyyyMMdd");

            string departureDate =
                checkOutDate.ToString("yyyyMMdd");

            // Convert room type.
            string roomClass;

            if (request.RoomType.Equals(
                "Standard",
                StringComparison.OrdinalIgnoreCase))
            {
                roomClass = "STD";
            }
            else
            {
                roomClass = "DLX";
            }

            // Convert INR into paise.
            int charge = decimal.ToInt32(
                request.TotalAmountInINR * 100m);

            // Create legacy request.
            LegacyBookingRequest legacyRequest =
                new LegacyBookingRequest(
                    request.EmployeeId,
                    request.HotelCode,
                    arrivalDate,
                    departureDate,
                    roomClass,
                    charge);

            // Call legacy provider.
            LegacyBookingResponse legacyResponse =
                legacyProvider.MakeReservation(legacyRequest);

            // Convert legacy response into common response.
            switch (legacyResponse.ResultCode)
            {
                case 0:
                    return new BookingResponse(
                        true,
                        legacyResponse.ConfirmationNumber,
                        legacyResponse.ChargedAmount / 100m,
                        "Hotel booked successfully using legacy provider.");

                case 1:
                    return new BookingResponse(
                        false,
                        "",
                        0m,
                        "Hotel is currently unavailable.");

                case 2:
                    return new BookingResponse(
                        false,
                        "",
                        0m,
                        "Invalid request received by legacy provider.");

                default:
                    return new BookingResponse(
                        false,
                        "",
                        0m,
                        "Unknown response received from legacy provider.");
            }
        }
    }
}