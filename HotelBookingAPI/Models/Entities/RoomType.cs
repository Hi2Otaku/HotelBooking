using HotelBookingAPI.Models.BaseEntities;

namespace HotelBookingAPI.Models.Entities
{
    public class RoomType : BaseAuditableEntity
    {
        public string Description { get; set; } = string.Empty;

    }
}
