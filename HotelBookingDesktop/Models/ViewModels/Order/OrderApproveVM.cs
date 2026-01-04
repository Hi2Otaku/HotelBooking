
namespace HotelBookingDesktop.Models.ViewModels.Order
{
    public class OrderApproveVM
    {
        public Guid orderItemId { get; set; }

        public Guid orderId { get; set; }
        public bool? isApproved { get; set; } = true;
    }
}
