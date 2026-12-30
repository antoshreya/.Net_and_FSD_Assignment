using TravelDesk.Models;

namespace TravelDesk.Providers
{
    public interface IHotelBookingProvider
    {
        string ProviderName { get; }

        BookingResponse Book(BookingRequest request);
    }
}