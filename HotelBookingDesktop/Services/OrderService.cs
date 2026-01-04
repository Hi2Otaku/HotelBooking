using HotelBookingAPI.Models.DTO.Service;
using HotelBookingDesktop.Extensions;
using HotelBookingDesktop.Interfaces;
using HotelBookingDesktop.Models.ViewModels.Order;


namespace HotelBookingDesktop.Services
{
    public class OrderService
    {
        private readonly IApiService _apiService;

        public OrderService(IApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<List<HotelBookingAPI.Models.DTO.ServiceBooking.OrderServiceDto>> GetAllOrders()
        {
            var result = await _apiService.GetAsync<ApiResponse<List<HotelBookingAPI.Models.DTO.ServiceBooking.OrderServiceDto>>>($"ServiceBooking/GetAllOrders");
            return result.Value!;
        }

        public async Task<bool> ApproveService(OrderApproveVM order)
        {
            var result = await _apiService.PutAsync<ApiResponse<bool>>($"ServiceBooking/ApproveService",order);
            return result.Value!;
        }
    }
}
