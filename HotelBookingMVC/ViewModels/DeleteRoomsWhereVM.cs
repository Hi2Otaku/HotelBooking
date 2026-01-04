using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace HotelBookingMVC.ViewModels
{
    public class DeleteRoomsWhereVM
    {
        [Required(ErrorMessage = "Filter criteria is required")]
        [Display(Name = "Filter By")]
        public string FilterBy { get; set; } = string.Empty;

        [Required(ErrorMessage = "Search term is required")]
        [Display(Name = "Search Term")]
        public string SearchTerm { get; set; } = string.Empty;

        public List<SelectListItem> FilterOptions { get; set; } = new()
        {
            new SelectListItem { Value = "roomnumber", Text = "Room Number" },
            new SelectListItem { Value = "roomid", Text = "Room ID" },
            new SelectListItem { Value = "capacity", Text = "Capacity" },
            new SelectListItem { Value = "available", Text = "Available (true/false)" },
            new SelectListItem { Value = "minprice", Text = "Minimum Price" },
            new SelectListItem { Value = "maxprice", Text = "Maximum Price" }
        };
    }
}