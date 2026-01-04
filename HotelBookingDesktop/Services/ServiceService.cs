using HotelBookingAPI.Extensions;
using HotelBookingAPI.Models.DTO.Service;
using HotelBookingDesktop.Extensions;
using HotelBookingDesktop.Interfaces;
using HotelBookingDesktop.Models.ViewModels.Service;

namespace HotelBookingDesktop.Services
{
    public class ServiceService
    {
        private readonly IApiService _apiService;
        public ServiceService(IApiService apiService) {
            _apiService = apiService;
        }

        public async Task<List<ServiceDto>> GetAllServices()
        {
            var result = await _apiService.GetAsync<ApiResponse<List<ServiceDto>>>($"Service/GetAll");
            return result.Value!;
        }

        public async Task<ServiceDto> GetServiceById(Guid serviceId)
        {
            var response = await _apiService.GetAsync<ApiResponse<ServiceDto>>($"Service/GetServiceById?serviceId={serviceId}");
            return response.Value!;
        }
        public async Task<CreateServiceDto> CreateService(ServiceVM serivceAddVM)
        {
            var response = await _apiService.PostAsync<ApiResponse<CreateServiceDto>>("Service/Create", serivceAddVM);
            return response.Value!;
        }

        public async Task<bool> AssignServiceToRoom(ServiceRoomVM serviceRoomVM)
        {
            var response = await _apiService.PutAsync<ApiResponse<bool>>($"Service/AssignServiceToRoom", serviceRoomVM);
            return response.Value!;
        }

        public async Task<ServiceDetailDto> GetServiceDetailById(Guid serviceId)
        {
            var response = await _apiService.GetAsync<ApiResponse<ServiceDetailDto>>($"Service/GetServiceDetailById?serviceId={serviceId}");
            return response.Value!;
        }

        public async Task<bool> AssignToAllRooms(Guid serviceId)
        {
            var response = await _apiService.PutAsync<ApiResponse<bool>>($"Service/AssignToAllRooms", serviceId);
            return response.Value!;
        }

        public async Task<bool> UpdateService(ServiceVM updateServiceVM)
        {
            var response = await _apiService.PutAsync<ApiResponse<bool>>("Service/Update", updateServiceVM);
            return response.Value!;
        }

        public async Task<bool> DeleteService(Guid serviceId)
        {
            var response = await _apiService.DeleteAsync($"Service/Delete?serviceId={serviceId}");
            return response;
        }
        public async Task<bool> UpdateServiceStatus(ServiceStatusVM serviceStatus)
        {
            var response = await _apiService.PutAsync<ApiResponse<bool>>("Service/UpdateStatus", serviceStatus);
            return response.Value!;
        }

    }
}
