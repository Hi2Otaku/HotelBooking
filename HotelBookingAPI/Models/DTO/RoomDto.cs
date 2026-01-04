using HotelBookingAPI.Models.DTO.Service;
using HotelBookingAPI.Models.Entities;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelBookingAPI.Models.DTO
{
    public class RoomDto
    {
        public Guid Id { get; set; }
        public string RoomId { get; set; } = string.Empty;
        public string RoomNumber { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public decimal PricePerNight { get; set; }
        public string Description { get; set; } = string.Empty;
        public bool IsAvailable { get; set; }
        public Guid RoomTypeId { get; set; }
        public string? RoomTypeName { get; set; } 
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public double AverageRating { get; set; }
        public int TotalReviews { get; set; }
        public virtual RoomType RoomType { get; set; }
        public virtual IEnumerable<ServiceDto>? Services { get; set; }
		public IEnumerable<ReviewResponseDto>? Reviews { get; set; }
        public IEnumerable<ImageDto>? Images { get; set; }

    }
}
