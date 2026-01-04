using System.ComponentModel.DataAnnotations;

namespace HotelBookingAPI.Models.BaseEntities
{
    public class BaseEntity
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
    }
}
