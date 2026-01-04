namespace HotelBookingAPI.Models.Enums
{
    public enum ServiceBookingStatus
    {
        Pending = 1, // Booking is pending confirmation
        Confirmed = 2, // Booking is confirmed
        Completed = 3, // Service has been completed
        Cancelled = 4 // Booking has been cancelled
    }
}
