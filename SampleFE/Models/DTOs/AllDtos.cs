using HotelBookingAPI.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace SampleFE.Models.DTOs
{
    // Auth
    public class LoginDto
    {
        public string Login { get; set; }
        public string Password { get; set; }
    }

    public class RegisterDto
    {
        public string UserName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
    }

    // Room & RoomType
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
        public IEnumerable<ImageDto>? Images { get; set; } = new List<ImageDto>();

    }

    public class ServiceRoomDto
    {
        public Guid ServiceId { get; set; }
        public List<Guid> SelectedRoomIds { get; set; } = new List<Guid>();
    }

    public class CreateRoomDto
    {
        [Required]
        public string RoomId { get; set; } = string.Empty;

        [Required]
        public string RoomNumber { get; set; } = string.Empty;

        public int Capacity { get; set; }

        public decimal PricePerNight { get; set; }

        public string Description { get; set; } = string.Empty;

        public bool IsAvailable { get; set; } = true;

        [Required]
        public Guid RoomTypeId { get; set; }
    }

    public class UpdateRoomDto
    {
        public string RoomId { get; set; }
        [Required]
        public string RoomNumber { get; set; }
        [Required(ErrorMessage = "Please select a room type.")]
        public Guid RoomTypeId { get; set; }
        [Required, Range(1, 10)]
        public int Capacity { get; set; }
        [Required, DataType(DataType.Currency), Display(Name = "Price Per Night")]
        public decimal PricePerNight { get; set; }
        [Required, StringLength(500)]
        public string Description { get; set; }
        [Display(Name = "Is this room currently available?")]
        public bool IsAvailable { get; set; }
    }

    public class RoomTypeDto
    {
        public Guid Id { get; set; }
        public string Description { get; set; }
    }

    // Booking
    public class RoomBookingDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid RoomId { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public decimal TotalPrice { get; set; }
        public int BookingStatus { get; set; }
    }
    public class ImageDto
    {
        public Guid Id { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public Guid? RoomId { get; set; }
        public Guid? ServiceId { get; set; }
    }
    public class UpdateRoomBookingDto
    {
        public Guid bookingId { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public BookingStatus BookingStatus { get; set; }
    }

    // Review
    public class ReviewResponseDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid RoomId { get; set; }
        public string Content { get; set; } = string.Empty;
        public double Rating { get; set; }
        public DateTime CreatedAt { get; set; }

        public string? UserName { get; set; }
        public string? UserEmail { get; set; }
    }

    public class CreateReviewDto
    {
        public Guid RoomId { get; set; }        
        public string Content { get; set; }
        public double Rating { get; set; }
    }

    // Service
    public class ServiceDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public bool IsAvailable { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
    }

    // User
    public class UserDto
    {
        public Guid Id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public DateTime? LastActive { get; set; }
        public List<string> Roles { get; set; }
    }

    public class CreateServiceDto
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public bool IsAvailable { get; set; } = true;
    }

    public class UpdateEmailConfirmDto
    {
        public Guid Id { get; set; }
        public string? Email { get; set; }
        public bool EmailConfirmed { get; set; } = false; // Default to true for email confirmation
    }
}
