using TravelDesk.Models;
using TravelDesk.Providers;

namespace TravelDesk.Services
{
    public class BookingService
    {
        private readonly BookingValidator validator =
            new BookingValidator();

        private readonly List<BookingHistory> bookingHistory =
            new List<BookingHistory>();

        public BookingResponse ProcessBooking(
            BookingRequest request,
            IHotelBookingProvider provider)
        {
            Console.WriteLine("\nValidating booking details...");

            if (!validator.Validate(request, out string errorMessage))
            {
                Console.WriteLine($"Validation Error: {errorMessage}");

                return new BookingResponse(
                    false,
                    "",
                    0m,
                    errorMessage);
            }

            Console.WriteLine("Validation successful.");
            Console.WriteLine($"Selected Provider: {provider.ProviderName}");

            // Common workflow: no provider-specific conversions here.
            BookingResponse response = provider.Book(request);

            if (response.IsSuccess)
            {
                bookingHistory.Add(
                    new BookingHistory(
                        provider.ProviderName,
                        request,
                        response));

                Console.WriteLine("\nBooking saved in history.");
            }
            else
            {
                Console.WriteLine(
                    "\nFailed booking was not added to successful history.");
            }

            return response;
        }

        public void DisplayBookingHistory()
        {
            Console.WriteLine("\n========== BOOKING HISTORY ==========");

            if (bookingHistory.Count == 0)
            {
                Console.WriteLine("No successful bookings available.");
                return;
            }

            foreach (BookingHistory history in bookingHistory)
            {
                Console.WriteLine("------------------------------------");
                Console.WriteLine(
                    $"Provider: {history.ProviderName}");

                Console.WriteLine(
                    $"Employee ID: {history.Request.EmployeeId}");

                Console.WriteLine(
                    $"Hotel Code: {history.Request.HotelCode}");

                Console.WriteLine(
                    $"Check-in: {history.Request.CheckInDate}");

                Console.WriteLine(
                    $"Nights: {history.Request.NumberOfNights}");

                Console.WriteLine(
                    $"Room Type: {history.Request.RoomType}");

                Console.WriteLine(
                    $"Amount: INR {history.Response.TotalAmountInINR:F2}");

                Console.WriteLine(
                    $"Reservation Reference: {history.Response.ReservationReference}");

                Console.WriteLine(
                    $"Message: {history.Response.Message}");
            }

            Console.WriteLine("------------------------------------");
        }
    }
}