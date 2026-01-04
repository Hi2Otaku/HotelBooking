namespace HotelBookingAPI.Models.Enums
{
    public enum RoomBookingStatus
    {
        Pending = 1, // Booking is new and not yet confirmed
        Confirmed = 2, // Booking is confirmed by the hotel
        CheckedIn = 3, // Guest has checked in
        Completed = 4, // Booking has been completed
        Cancelled = 5, // Booking has been cancelled
        NoShow = 6 // Guest did not show up for the booking
    }
}
