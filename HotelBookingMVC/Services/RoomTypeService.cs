using HotelBookingAPI.Models.DTO;
using HotelBookingAPI.Models.Entities;
using HotelBookingMVC.Common;
using HotelBookingMVC.Interfaces.Api;
using HotelBookingMVC.Services.Api;

namespace HotelBookingMVC.Services
{
    public class RoomTypeService(IApiService apiService)
    {
        private readonly IApiService _apiService = apiService;
        public async Task<List<RoomTypeDto>> GetAllType()
        {
            var response = await _apiService.GetAsync<ApiResponse<List<RoomTypeDto>>>("RoomType/GetAll");
            return response.Value!;
        }


    }
}
