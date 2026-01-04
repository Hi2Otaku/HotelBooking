using HotelBookingAPI.Extensions;
using HotelBookingAPI.Models.DTO.Service;
using HotelBookingAPI.Models.Entities;
using HotelBookingMVC.Common;
using HotelBookingMVC.Interfaces.Api;
using HotelBookingMVC.Services.Api;
using HotelBookingMVC.ViewModels;
using HotelBookingMVC.ViewModels.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace HotelBookingMVC.Services
{
    public class ServiceService(IApiService apiService)
    {
        private readonly IApiService _apiService = apiService;
        public async Task<List<ServiceDto>> GetAllServices() //need DTO 
        {
            var response = await _apiService.GetAsync<ApiResponse<List<ServiceDto>>>("Service/GetAll");
            return response.Value!;
        }

        public async Task<bool> DeleteService(Guid serviceId)
        {
            var response = await _apiService.DeleteAsync($"Service/Delete?serviceId={serviceId}");
            return response;
        }

        public async Task<CreateServiceDto> CreateService(ServiceVM serivceAddVM)
        {
            var response = await _apiService.PostAsync<ApiResponse<CreateServiceDto>>("Service/Create", serivceAddVM);
            return response.Value!;
        }
        public async Task<bool> UpdateService(ServiceVM updateServiceVM)
        {
            var response = await _apiService.PutAsync<ApiResponse<bool>>("Service/Update", updateServiceVM);
            return response.Value!;
        }

        public async Task<ServiceDetailDto> GetServiceDetailById(Guid serviceId) 
        {
            var response = await _apiService.GetAsync<ApiResponse<ServiceDetailDto>>($"Service/GetServiceDetailById?serviceId={serviceId}");
            return response.Value!;
        }

        public async Task<ServiceDto> GetServiceById(Guid serviceId)
        {
            var response = await _apiService.GetAsync<ApiResponse<ServiceDto>>($"Service/GetServiceById?serviceId={serviceId}");
            return response.Value!;
        }

        public async Task<PagedResult<ServiceDto>> GetPagedService(int? page, int? pageSize, 
          string? query, string? sortBy, string? status, string? order)
        {
            var response = await _apiService.GetAsync<ApiResponse<PagedResult<ServiceDto>>>(
                $"Service/GetPaged?page={page}&size={pageSize}&query={query}" +
                $"&sortBy={sortBy}&status={status}&order={order}");
            return response.Value!;
        }

        public async Task<bool> UpdateServiceStatus(ServiceStatusVM serviceStatus)
        {
            var response = await _apiService.PutAsync<ApiResponse<bool>>("Service/UpdateStatus", serviceStatus);
            return response.Value!;
        }

        public async Task<bool> AssignServiceToRoom(ServiceRoomVM serviceRoomVM)
        {
            var response = await _apiService.PutAsync<ApiResponse<bool>>($"Service/AssignServiceToRoom", serviceRoomVM);
            return response.Value!;
        }

        public async Task<bool> AssignToAllRooms(Guid serviceId)
        {
            var response = await _apiService.PutAsync<ApiResponse<bool>>($"Service/AssignToAllRooms", serviceId);
            return response.Value!;
        }
    }
}
