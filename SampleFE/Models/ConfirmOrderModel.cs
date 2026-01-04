namespace SampleFE.Models
{
    public class ConfirmOrderModel
    {
        public Guid RoomBookingId { get; set; }
        public List<Guid> ServiceIds { get; set; } = new();
    }
}
