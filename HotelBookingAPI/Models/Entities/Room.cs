using HotelBookingAPI.Models.BaseEntities;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace HotelBookingAPI.Models.Entities
{
    public class Room : BaseAuditableEntity
    {
        public string RoomId { get; set; } = string.Empty;
        public string RoomNumber { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public decimal PricePerNight { get; set; }
        public string Description { get; set; } = string.Empty;
        public bool IsAvailable { get; set; } = true;
        [ForeignKey(nameof(RoomType))]
        public Guid RoomTypeId { get; set; }

        // Navigation properties
        [JsonIgnore]
        public virtual RoomType? RoomType { get; set; } = null!;
        [JsonIgnore]
        public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
        [JsonIgnore]
        public virtual ICollection<Service> Services { get; set; } = new List<Service>();
        [JsonIgnore]
        public virtual ICollection<Image> Images { get; set; } = new List<Image>();

    }
}
