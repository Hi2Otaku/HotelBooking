using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace HotelBookingMVC.ViewModels
{
    public class RoomEditVM
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Room ID is required")]
        [Display(Name = "Room ID")]
        public string RoomId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Room Number is required")]
        [Display(Name = "Room Number")]
        public string RoomNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Capacity is required")]
        [Range(1, 20, ErrorMessage = "Capacity must be between 1 and 20")]
        [Display(Name = "Capacity")]
        public int Capacity { get; set; }

        [Required(ErrorMessage = "Price per night is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
        [Display(Name = "Price Per Night")]
        [DataType(DataType.Currency)]
        public decimal PricePerNight { get; set; }

        [Display(Name = "Description")]
        [DataType(DataType.MultilineText)]
        public string Description { get; set; } = string.Empty;

        [Display(Name = "Available")]
        public bool IsAvailable { get; set; } = true;

        [Required(ErrorMessage = "Room Type is required")]
        [Display(Name = "Room Type")]
        public Guid RoomTypeId { get; set; }

        // For dropdown list
        public List<SelectListItem> RoomTypes { get; set; } = new();
    }
}