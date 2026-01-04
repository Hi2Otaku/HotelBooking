namespace HotelBookingAPI.Models.DTO.Service
{
    public class ServicesInRoomDto
    {
        public Guid RoomId { get; set; }
        public List<ServiceDto> Services { get; set; }
    }
}
