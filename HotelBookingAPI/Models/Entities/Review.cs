using HotelBookingAPI.Models.BaseEntities;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace HotelBookingAPI.Models.Entities
{
    public class Review : BaseAuditableEntity
    {
        [ForeignKey(nameof(User))]
        public Guid UserId { get; set; }
        [ForeignKey(nameof(Room))]  
        public Guid RoomId { get; set; }
        public string Content { get; set; } = string.Empty;
        public double Rating { get; set; }

        [JsonIgnore]
        public virtual User? User { get; set; } = null!;
        [JsonIgnore]
        public virtual Room? Room { get; set; } = null!;
    }
}
