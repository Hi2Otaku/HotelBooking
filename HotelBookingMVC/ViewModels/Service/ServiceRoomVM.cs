namespace HotelBookingMVC.ViewModels.Service
{
    public class ServiceRoomVM
    {
        public Guid ServiceId { get; set; }
        public List<Guid> SelectedRoomIds { get; set; } = new List<Guid>();
    }
}
