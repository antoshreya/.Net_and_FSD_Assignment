namespace TravelDesk.Models
{
    public class LegacyBookingResponse
    {
        public int ResultCode { get; set; }
        public string ConfirmationNumber { get; set; }
        public int ChargedAmount { get; set; }

        public LegacyBookingResponse(
            int resultCode,
            string confirmationNumber,
            int chargedAmount)
        {
            ResultCode = resultCode;
            ConfirmationNumber = confirmationNumber;
            ChargedAmount = chargedAmount;
        }
    }
}