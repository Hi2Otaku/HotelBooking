using HotelBookingDesktop.Interfaces;
using System.Windows;
using System.Text;
using System.Globalization;
using System.Web;
using System.Text.Json;
using HotelBookingAPI.Models.Entities;
using HotelBookingDesktop.Extensions;
using HotelBookingDesktop.Models.DTO;
using HotelBookingDesktop.Models.ViewModels.Room;
using System.Net.Http;
using System.Diagnostics;
using System.Text.Json.Serialization;

namespace HotelBookingDesktop.Services
{
    public class ImageService
    {
        private readonly IApiService _apiService;

        public ImageService(IApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<List<ImageDto>> GetImagesByRoomIdAsync(Guid roomId)
        {
            var endpoint1 = $"Image/{roomId}";
            var endpoint2 = $"Image/GetImagesByRoomId/{roomId}";

            try
            {
                var images1 = await _apiService.GetAsync<List<ImageDto>>(endpoint1);
                if (images1 != null && images1.Any())
                    return images1; 
            }
            catch
            {
            }

            try
            {
                var images2 = await _apiService.GetAsync<List<ImageDto>>(endpoint2);
                return images2 ?? new List<ImageDto>();
            }
            catch
            {
                return new List<ImageDto>();
            }
        }


        public async Task<bool> CreateImageAsync(CreateImageDto createImageDto)
        {
            try
            {
                var result = await _apiService.PostAsync<object>("Image/Create", createImageDto);
                return result != null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating image: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        public async Task<int> GetImageCountByRoomIdAsync(Guid roomId)
        {
            var result = await _apiService.GetAsync<object>($"Image/CountImagesByRoomId/{roomId}");
            if (result is JsonElement jsonElement && jsonElement.TryGetProperty("imageCount", out var countProp))
            {
                return countProp.GetInt32();
            }
            return 0;
        }
        public async Task<bool> DeleteImageAsync(Guid imageId)
        {
            try
            {
                return await _apiService.DeleteAsync($"Image/Delete/{imageId}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting image: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }
    }
}