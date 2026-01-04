using HotelBookingAPI.Models.DTO;
using HotelBookingMVC.Common;
using HotelBookingMVC.Interfaces.Api;
using HotelBookingMVC.ViewModels;

namespace HotelBookingMVC.Services
{
    public class ReviewService(IApiService apiService)
    {
        private readonly IApiService _apiService = apiService;

        public async Task<List<ReviewResponseDto>> GetReviewsByRoomIdAsync(Guid roomId)
        {
            var response = await _apiService.GetAsync<List<ReviewResponseDto>>($"Review/GetByRoomId/{roomId}");
            return response ?? new List<ReviewResponseDto>();
        }

        public async Task<ReviewResponseDto?> GetReviewByIdAsync(Guid reviewId)
        {
            var response = await _apiService.GetAsync<ReviewResponseDto>($"Review/GetById?reviewId={reviewId}");
            return response;
        }

        public async Task<bool> CreateReviewAsync(CreateReviewVM model)
        {
            var response = await _apiService.PostAsync<ApiResponse<bool>>("Review/Create", model);
            return response.Value!;
        }


        public async Task<bool> DeleteReviewAsync(Guid reviewId)
        {
            if (reviewId == Guid.Empty)
            {
                throw new ArgumentException("Review ID cannot be empty");
            }

            var response = await _apiService.DeleteAsync($"Review/Delete/{reviewId}");
            return response;
        }
    }
}