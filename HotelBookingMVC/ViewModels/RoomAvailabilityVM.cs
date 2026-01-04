namespace HotelBookingMVC.ViewModels
{
    public class RoomAvailabilityVM
    {
        public Guid RoomId { get; set; }
        public string RoomNumber { get; set; } = string.Empty;
        public bool IsAvailable { get; set; }
    }
}