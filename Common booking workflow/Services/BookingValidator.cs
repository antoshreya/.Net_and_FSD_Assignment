using System.Globalization;
using TravelDesk.Models;

namespace TravelDesk.Services
{
    public class BookingValidator
    {
        public bool Validate(
            BookingRequest request,
            out string errorMessage)
        {
            errorMessage = "";

            if (string.IsNullOrWhiteSpace(request.EmployeeId))
            {
                errorMessage = "Employee ID is required.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(request.HotelCode))
            {
                errorMessage = "Hotel code is required.";
                return false;
            }

            DateTime checkInDate;

            bool validDate = DateTime.TryParseExact(
                request.CheckInDate,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out checkInDate);

            if (!validDate)
            {
                errorMessage =
                    "Invalid check-in date. Use yyyy-MM-dd format.";

                return false;
            }

            if (request.NumberOfNights < 1 ||
                request.NumberOfNights > 30)
            {
                errorMessage =
                    "Number of nights must be between 1 and 30.";

                return false;
            }

            if (!request.RoomType.Equals(
                "Standard",
                StringComparison.OrdinalIgnoreCase) &&
                !request.RoomType.Equals(
                "Deluxe",
                StringComparison.OrdinalIgnoreCase))
            {
                errorMessage =
                    "Room type must be Standard or Deluxe.";

                return false;
            }

            if (request.TotalAmountInINR <= 0 ||
                request.TotalAmountInINR > 100000)
            {
                errorMessage =
                    "Amount must be greater than zero and at most 100000 INR.";

                return false;
            }

            if (decimal.Round(
                request.TotalAmountInINR, 2) !=
                request.TotalAmountInINR)
            {
                errorMessage =
                    "Amount cannot contain more than two decimal places.";

                return false;
            }

            return true;
        }
    }
}