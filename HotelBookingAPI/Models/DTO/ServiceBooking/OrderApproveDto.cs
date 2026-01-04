namespace HotelBookingAPI.Models.DTO.ServiceBooking
{
    public class OrderApproveDto
    {
        public Guid orderItemId { get; set; }

        public Guid orderId { get; set; }
        public bool? isApproved { get; set; } = true;
    }
}
