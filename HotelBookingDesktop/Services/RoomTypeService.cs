using HotelBookingDesktop.Interfaces;
using System.Windows;
using HotelBookingDesktop.Models.DTO;

namespace HotelBookingDesktop.Services
{
    public class RoomTypeService(IApiService apiService)
    {
        private readonly IApiService _apiService = apiService;

        public async Task<List<RoomTypeDto>> GetAllAsync()
        {
            try
            {
                var fullUrl = "https://localhost:7019/api/RoomType/GetAll";

                var response = await _apiService.GetAsync<List<RoomTypeDto>>("RoomType/GetAll");
                return response ?? new List<RoomTypeDto>();
            }
            catch (Exception ex)
            {
                return new List<RoomTypeDto>();
            }
        }

        public async Task<RoomTypeDto?> GetByIdAsync(Guid id)
        {
            try
            {
                var response = await _apiService.GetAsync<RoomTypeDto>($"RoomType/GetById/{id}");
                return response;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
