namespace HotelBookingAPI.Models.DTO.Service
{
    public class ServiceRoomDto
    {
        public Guid ServiceId { get; set; }
        public List<Guid> SelectedRoomIds { get; set; } = new List<Guid>();
    }
}
