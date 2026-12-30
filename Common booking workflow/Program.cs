using System.Globalization;
using TravelDesk.Models;
using TravelDesk.Providers;
using TravelDesk.Adapters;
using TravelDesk.Services;

namespace TravelDesk
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create providers.
            InternalHotelProvider internalProvider =
                new InternalHotelProvider();

            LegacyHotelProvider legacyProvider =
                new LegacyHotelProvider();

            // Create adapter for legacy provider.
            LegacyHotelAdapter legacyAdapter =
                new LegacyHotelAdapter(legacyProvider);

            // Create common booking service.
            BookingService bookingService =
                new BookingService();

            while (true)
            {
                Console.WriteLine("\n======================================");
                Console.WriteLine("       TRAVELDESK BOOKING SYSTEM");
                Console.WriteLine("======================================");
                Console.WriteLine("1. Book using Internal Provider");
                Console.WriteLine("2. Book using Legacy Provider");
                Console.WriteLine("3. Display Booking History");
                Console.WriteLine("4. Exit");
                Console.WriteLine("======================================");

                Console.Write("Enter your choice: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        BookHotel(
                            bookingService,
                            internalProvider);
                        break;

                    case "2":
                        BookHotel(
                            bookingService,
                            legacyAdapter);
                        break;

                    case "3":
                        bookingService.DisplayBookingHistory();
                        break;

                    case "4":
                        Console.WriteLine(
                            "Thank you for using TravelDesk!");

                        return;

                    default:
                        Console.WriteLine("Invalid menu choice.");
                        break;
                }
            }
        }

        static void BookHotel(
            BookingService bookingService,
            IHotelBookingProvider provider)
        {
            Console.WriteLine("\n========== HOTEL BOOKING ==========");

            Console.Write("Enter Employee ID: ");
            string employeeId = Console.ReadLine() ?? "";

            Console.Write("Enter Hotel Code: ");
            string hotelCode = Console.ReadLine() ?? "";

            Console.Write("Enter Check-in Date (yyyy-MM-dd): ");
            string checkInDate = Console.ReadLine() ?? "";

            Console.Write("Enter Number of Nights: ");
            string nightsInput = Console.ReadLine() ?? "";

            int.TryParse(nightsInput, out int numberOfNights);

            Console.Write("Enter Room Type (Standard/Deluxe): ");
            string roomType = Console.ReadLine() ?? "";

            Console.Write("Enter Total Amount in INR: ");
            string amountInput = Console.ReadLine() ?? "";

            decimal.TryParse(
                amountInput,
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out decimal amount);

            BookingRequest request = new BookingRequest(
                employeeId,
                hotelCode,
                checkInDate,
                numberOfNights,
                roomType,
                amount);

            BookingResponse response =
                bookingService.ProcessBooking(request, provider);

            DisplayBookingResult(response);
        }

        static void DisplayBookingResult(BookingResponse response)
        {
            Console.WriteLine("\n========== BOOKING RESULT ==========");

            Console.WriteLine(
                $"Status: {(response.IsSuccess ? "SUCCESS" : "FAILED")}");

            Console.WriteLine(
                $"Reservation Reference: " +
                $"{(string.IsNullOrEmpty(response.ReservationReference) ? "N/A" : response.ReservationReference)}");

            Console.WriteLine(
                $"Total Amount: INR {response.TotalAmountInINR:F2}");

            Console.WriteLine($"Message: {response.Message}");

            Console.WriteLine("====================================");
        }
    }
}