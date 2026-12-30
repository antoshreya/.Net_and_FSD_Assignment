namespace TravelDesk.Models
{
    public class BookingRequest
    {
        public string EmployeeId { get; set; }
        public string HotelCode { get; set; }
        public string CheckInDate { get; set; }
        public int NumberOfNights { get; set; }
        public string RoomType { get; set; }
        public decimal TotalAmountInINR { get; set; }

        public BookingRequest(
            string employeeId,
            string hotelCode,
            string checkInDate,
            int numberOfNights,
            string roomType,
            decimal totalAmountInINR)
        {
            EmployeeId = employeeId;
            HotelCode = hotelCode;
            CheckInDate = checkInDate;
            NumberOfNights = numberOfNights;
            RoomType = roomType;
            TotalAmountInINR = totalAmountInINR;
        }
    }
}