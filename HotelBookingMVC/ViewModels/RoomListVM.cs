using HotelBookingAPI.Models.DTO;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HotelBookingMVC.ViewModels
{
    public class RoomListVM
    {
        public List<RoomDto> Rooms { get; set; } = new();
        public List<SelectListItem> RoomTypes { get; set; } = new();

        public int TotalCount { get; set; }
        public int CurrentPage { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalPages { get; set; }
        public bool HasPreviousPage { get; set; }
        public bool HasNextPage { get; set; }
        public string? FilterBy { get; set; }
        public string? SearchTerm { get; set; }
        public string SortBy { get; set; } = "roomnumber";
        public string SortOrder { get; set; } = "asc";
    }
}