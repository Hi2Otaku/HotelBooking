namespace HotelBookingAPI.Models.DTO.ServiceBooking
{
    public class OrderServiceCreateDto
    {
        public Guid RoomBookingId { get; set; }
        public List<Guid> ServiceIds { get; set; } = new();
    }
}
