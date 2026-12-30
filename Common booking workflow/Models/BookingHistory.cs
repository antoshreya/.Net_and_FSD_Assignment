namespace TravelDesk.Models
{
    public class BookingHistory
    {
        public string ProviderName { get; set; }
        public BookingRequest Request { get; set; }
        public BookingResponse Response { get; set; }

        public BookingHistory(
            string providerName,
            BookingRequest request,
            BookingResponse response)
        {
            ProviderName = providerName;
            Request = request;
            Response = response;
        }
    }
}