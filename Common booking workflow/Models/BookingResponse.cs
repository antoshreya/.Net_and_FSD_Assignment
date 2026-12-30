namespace TravelDesk.Models
{
    public class BookingResponse
    {
        public bool IsSuccess { get; set; }
        public string ReservationReference { get; set; }
        public decimal TotalAmountInINR { get; set; }
        public string Message { get; set; }

        public BookingResponse(
            bool isSuccess,
            string reservationReference,
            decimal totalAmountInINR,
            string message)
        {
            IsSuccess = isSuccess;
            ReservationReference = reservationReference;
            TotalAmountInINR = totalAmountInINR;
            Message = message;
        }
    }
}