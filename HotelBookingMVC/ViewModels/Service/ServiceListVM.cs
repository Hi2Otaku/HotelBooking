using HotelBookingAPI.Extensions;
using HotelBookingAPI.Models.Entities;

namespace HotelBookingMVC.ViewModels.Service
{
    public class ServiceListVM
    {
        public List<HotelBookingAPI.Models.DTO.Service.ServiceDto> Services { get; set; } = new();

        public PagedResult<HotelBookingAPI.Models.DTO.Service.ServiceDto> PagedServices { get; set; }
    }
}
