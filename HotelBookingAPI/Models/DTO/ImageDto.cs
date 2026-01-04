using HotelBookingAPI.Models.DTO.Service;
using HotelBookingAPI.Models.Entities;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelBookingAPI.Models.DTO
{
    public class ImageDto
    {
        public Guid Id { get; set; }
        public string ImageUrl { get; set; } = string.Empty;        
        public Guid? RoomId { get; set; }
        public virtual Room? Room { get; set; } = null!;        
        public Guid? ServiceId { get; set; }
        public virtual ServiceDto? Service { get; set; } = null!;
    }
}
