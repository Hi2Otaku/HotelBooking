using HotelBookingAPI.Models.BaseEntities;

namespace HotelBookingAPI.Models.Entities
{
    public class User : BaseUser
    {
        public DateTime? LastActive {get; set;}

        public virtual ICollection<Notification>? Notifications { get; set; } = [];
    }
}
