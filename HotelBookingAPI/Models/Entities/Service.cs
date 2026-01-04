using HotelBookingAPI.Models.BaseEntities;
using System.Text.Json.Serialization;

namespace HotelBookingAPI.Models.Entities
{
    public class Service : BaseAuditableEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public bool IsAvailable { get; set; } = true;

        public string ImageUrl { get; set; } = "https://earlsmere.co.uk/cdn/shop/products/STG-00127-SWL-Grouped-01.png?v=1644241639";
        public virtual ICollection<Room> Rooms { get; set; } = new List<Room>();
    }
}
