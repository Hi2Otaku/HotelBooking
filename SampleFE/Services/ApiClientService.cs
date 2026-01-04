
﻿using HotelBookingAPI.Models.DTO;
using HotelBookingAPI.Models.DTO.RoomBooking;
using HotelBookingAPI.Models.DTO.ServiceBooking;
using HotelBookingAPI.Models.Entities;
using Microsoft.Identity.Client;
using SampleFE.Models;
using SampleFE.Models.DTOs;
using System.Linq.Dynamic.Core;
using System.Net.Http.Headers;
using System.Web;

namespace SampleFE.Services
{
	public class ApiClientService
	{
		private readonly HttpClient _httpClient;
		private readonly IHttpContextAccessor _httpContextAccessor;

		public ApiClientService(HttpClient httpClient, IHttpContextAccessor httpContextAccessor)
		{
			_httpClient = httpClient;
			_httpContextAccessor = httpContextAccessor;
		}

		private void AddAuthorizationHeader()
		{
			var token = _httpContextAccessor.HttpContext?.Request.Cookies["HotelBookingAuthToken"];
			if (!string.IsNullOrEmpty(token))
			{
				_httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			}

		}

		// --- Auth & User Methods ---
		public async Task<HttpResponseMessage> LoginAsync(Models.DTOs.LoginDto dto) => await _httpClient.PostAsJsonAsync("api/Auth/Login", dto);
		public async Task<HttpResponseMessage> RegisterAsync(Models.DTOs.RegisterDto dto) => await _httpClient.PostAsJsonAsync("api/Auth/Register", dto);
		public async Task LogoutAsync() => await _httpClient.PostAsync("api/Auth/Logout", null);
		public async Task<PagedResult<UserDto>> GetPagedUsersAsync(int page = 1, int size = 10)
		{
			AddAuthorizationHeader();
			return await _httpClient.GetFromJsonAsync<PagedResult<UserDto>>($"api/User/GetPaged?page={page}&size={size}");
		}

		public async Task<List<string>> GetUserRole(Guid userId) => await _httpClient.GetFromJsonAsync<List<string>>($"api/User/GetUserRoles/{userId}");
		// --- Room & RoomType Methods ---
		public async Task<IEnumerable<Models.DTOs.RoomDto>> GetAllRoomsAsync()
		{
			AddAuthorizationHeader();
			return await _httpClient.GetFromJsonAsync<IEnumerable<Models.DTOs.RoomDto>>($"api/Room/GetAll");
		}
		public async Task<IEnumerable<Models.DTOs.RoomDto>> GetAllRoomsODataAsync(string odataQuery = "")
		{
			AddAuthorizationHeader();
			return await _httpClient.GetFromJsonAsync<IEnumerable<Models.DTOs.RoomDto>>($"odata/Room?{odataQuery}");
		}
		public async Task<Models.DTOs.RoomDto> GetRoomByIdAsync(Guid roomId)
		{
			AddAuthorizationHeader();
			return await _httpClient.GetFromJsonAsync<Models.DTOs.RoomDto>($"api/Room/GetById/{roomId}");
		}
		public async Task<HttpResponseMessage> CreateRoomAsync(Models.DTOs.CreateRoomDto dto)
		{
			AddAuthorizationHeader();
			return await _httpClient.PostAsJsonAsync("api/Room/Create", dto);
		}
		public async Task<HttpResponseMessage> UpdateRoomAsync(Guid roomId, Models.DTOs.UpdateRoomDto dto)
		{
			AddAuthorizationHeader();
			return await _httpClient.PutAsJsonAsync($"api/Room/Update?roomId={roomId}", dto);
		}
		public async Task<HttpResponseMessage> DeleteRoomAsync(Guid roomId)
		{
			AddAuthorizationHeader();
			return await _httpClient.DeleteAsync($"api/Room/Delete?roomId={roomId}");
		}
		public async Task<IEnumerable<Models.DTOs.RoomTypeDto>> GetAllRoomTypesAsync()
		{
			AddAuthorizationHeader();
			return await _httpClient.GetFromJsonAsync<IEnumerable<Models.DTOs.RoomTypeDto>>("api/RoomType/GetAll");
		}

		public async Task<bool> IsRoomAvailableForDates(Guid roomId, DateTime checkIn, DateTime checkOut)
		{
			string odataQuery = $"$filter=RoomId eq {roomId} and CheckInDate lt {checkOut:yyyy-MM-dd} and CheckOutDate gt {checkIn:yyyy-MM-dd}";
			var bookingsForRoom = await GetAllRoomBookingsODataAsync(odataQuery);

			// A conflict exists if the new booking starts before an existing one ends,
			// AND the new booking ends after that existing one starts.
			Console.WriteLine((bookingsForRoom == null || !bookingsForRoom.Any()) ? "true" : "false");
			return (bookingsForRoom == null || !bookingsForRoom.Any()) ? true : false;
		}
		// --- Booking Methods ---
		public async Task<PagedResult<SampleFE.Models.DTOs.RoomBookingDto>> GetPagedBookingsAsync(int page = 1, int size = 10)
		{
			AddAuthorizationHeader();
			return await _httpClient.GetFromJsonAsync<PagedResult<SampleFE.Models.DTOs.RoomBookingDto>>($"api/Booking/GetPaged?page={page}&size={size}");
		}
		public async Task<IEnumerable<SampleFE.Models.DTOs.RoomBookingDto>>? GetAllRoomBookingsAsync()
		{
			AddAuthorizationHeader();
			return await _httpClient.GetFromJsonAsync<IEnumerable<SampleFE.Models.DTOs.RoomBookingDto>>($"api/Booking/GetAll");
		}
		public async Task<IEnumerable<SampleFE.Models.DTOs.RoomBookingDto>> GetAllRoomBookingsODataAsync(string odataQuery = "")
		{
			AddAuthorizationHeader();
			return await _httpClient.GetFromJsonAsync<IEnumerable<SampleFE.Models.DTOs.RoomBookingDto>>($"odata/Booking?{odataQuery}");
		}
		public async Task<SampleFE.Models.DTOs.RoomBookingDto> GetBookingByIdAsync(Guid bookingId)
		{
			AddAuthorizationHeader();
			return await _httpClient.GetFromJsonAsync<SampleFE.Models.DTOs.RoomBookingDto>($"api/Booking/Get/{bookingId}");
		}
		public async Task<HttpResponseMessage> CreateBookingAsync(SampleFE.Models.DTOs.RoomBookingDto dto)
		{
			AddAuthorizationHeader();
			return await _httpClient.PostAsJsonAsync("api/Booking/Create", dto);
		}
		public async Task<HttpResponseMessage> UpdateBookingAsync(Models.DTOs.UpdateRoomBookingDto dto)
		{
			AddAuthorizationHeader();
			return await _httpClient.PutAsJsonAsync($"api/Booking/Update/{dto.bookingId}", dto);
		}
		public async Task<HttpResponseMessage> DeleteBookingAsync(Guid bookingId)
		{
			AddAuthorizationHeader();
			return await _httpClient.DeleteAsync($"api/Booking/Delete/{bookingId}");
		}

		// --- Service Methods ---
		public async Task<List<HotelBookingAPI.Models.DTO.Service.ServiceDto>> GetAllServicesAsync()
		{
			AddAuthorizationHeader();
			return await _httpClient.GetFromJsonAsync<List<HotelBookingAPI.Models.DTO.Service.ServiceDto>>($"api/Service/GetAll");
		}
		public async Task<PagedResult<ServiceDto>> GetPagedServicesAsync(int page = 1, int size = 10)
		{
			AddAuthorizationHeader();
			return await _httpClient.GetFromJsonAsync<PagedResult<ServiceDto>>($"api/Service/GetPaged?page={page}&size={size}");
		}
		public async Task<HotelBookingAPI.Models.DTO.Service.ServiceDto> GetServiceByIdAsync(Guid serviceId)
		{
			AddAuthorizationHeader();
			return await _httpClient.GetFromJsonAsync<HotelBookingAPI.Models.DTO.Service.ServiceDto>($"api/Service/GetServiceById?serviceId={serviceId}");
		}
		public async Task<HttpResponseMessage> CreateServiceAsync(HotelBookingAPI.Models.DTO.Service.CreateServiceDto dto)
		{
			AddAuthorizationHeader();
			return await _httpClient.PostAsJsonAsync("api/Service/Create", dto);
		}
		public async Task<HttpResponseMessage> UpdateServiceAsync(HotelBookingAPI.Models.DTO.UpdateServiceDto dto)
		{
			AddAuthorizationHeader();
			return await _httpClient.PutAsJsonAsync("api/Service/Update", dto);
		}
		public async Task<HttpResponseMessage> DeleteServiceAsync(Guid serviceId)
		{
			AddAuthorizationHeader();
			return await _httpClient.DeleteAsync($"api/Service/Delete?serviceId={serviceId}");
		}
		public async Task<IEnumerable<ServiceDto>> GetAllServicesODataAsync(string odataQuery = "")
		{
			AddAuthorizationHeader();
			return await _httpClient.GetFromJsonAsync<IEnumerable<ServiceDto>>($"odata/Service?{odataQuery}");
		}

		// PUT: /api/Service/AssignServicesToRoom
		public async Task AssignServicesToRoomAsync(ServicesRoomDto assignment)
		{
			AddAuthorizationHeader();
			var response = await _httpClient.PutAsJsonAsync("/api/Service/AssignServicesToRoom", assignment);			
		}

		// PUT: /api/Service/AssignServiceToRoom
		public async Task AssignServiceToRoomAsync(ServiceRoomDto assignment)
		{
			AddAuthorizationHeader();
			var response = await _httpClient.PutAsJsonAsync("/api/Service/AssignServiceToRoom", assignment);
			response.EnsureSuccessStatusCode();
		}

		// PUT: /api/Service/AssignToAllRooms
		public async Task AssignToAllRoomsAsync(int id)
		{
			AddAuthorizationHeader();
			var response = await _httpClient.PutAsJsonAsync("/api/Service/AssignToAllRooms", id);
			response.EnsureSuccessStatusCode();
		}

		// --- Review Methods ---
		public async Task<IEnumerable<Models.DTOs.ReviewResponseDto>> GetAllReviewsODataAsync(string odataQuery = "")
		{
			AddAuthorizationHeader();
			return await _httpClient.GetFromJsonAsync<IEnumerable<Models.DTOs.ReviewResponseDto>>($"odata/Review?{odataQuery}");
		}

		public async Task<Models.DTOs.ReviewResponseDto?> GetReviewByIdAsync(Guid reviewId)
		{
			AddAuthorizationHeader();
			return await _httpClient.GetFromJsonAsync<Models.DTOs.ReviewResponseDto>($"api/Review/GetById?reviewId={reviewId}");
		}
		public async Task<IEnumerable<Models.DTOs.ReviewResponseDto>> GetReviewsByRoomIdAsync(Guid roomId)
		{
			AddAuthorizationHeader();
			return await _httpClient.GetFromJsonAsync<IEnumerable<Models.DTOs.ReviewResponseDto>>($"api/Review/GetByRoomId/{roomId}");
		}
		public async Task<HttpResponseMessage> CreateReviewAsync(Models.DTOs.CreateReviewDto dto)
		{
			AddAuthorizationHeader();
			return await _httpClient.PostAsJsonAsync("api/Review/Create", dto);
		}
		public async Task<HttpResponseMessage> DeleteReviewAsync(Guid reviewId)
		{
			AddAuthorizationHeader();
			return await _httpClient.DeleteAsync($"api/Review/Delete/{reviewId}");
		}

		// User Methods //

		// POST: /api/User/UpdateEmailConfirm
		public async Task<HttpResponseMessage> UpdateEmailConfirm(UpdateEmailConfirmDto dto)
		{
			AddAuthorizationHeader();
			return await _httpClient.PutAsJsonAsync($"api/User/UpdateEmailConfirm", dto);
		}

		// GET: /api/User/GetAccountDetails
		public async Task<UserProfileDto> GetAccountDetailsAsync()
		{
			AddAuthorizationHeader();
			return await _httpClient.GetFromJsonAsync<UserProfileDto>("api/User/GetAccountDetails");
		}

		// GET: /api/User/GetUserById/{userId}
		public async Task<UserDto> GetUserByIdAsync(Guid userId)
		{
			AddAuthorizationHeader();
			return await _httpClient.GetFromJsonAsync<UserDto>($"api/User/GetUserById/{userId}");
		}

		// GET: /api/User/GetUserByEmail?email={email}
		public async Task<UserDto> GetUserByEmailAsync(string email)
		{
			AddAuthorizationHeader();
			return await _httpClient.GetFromJsonAsync<UserDto>($"api/User/GetUserByEmail?email={email}");
		}

		// GET: /api/User/GetUserByUsername?username={username}
		public async Task<UserDto> GetUserByUsernameAsync(string username)
		{
			AddAuthorizationHeader();
			return await _httpClient.GetFromJsonAsync<UserDto>($"api/User/GetUserByUsername?username={username}");
		}

		// GET: /api/User/GetUserRoles/{userId}
		public async Task<List<string>> GetUserRolesAsync(string userId)
		{
			AddAuthorizationHeader();
			return await _httpClient.GetFromJsonAsync<List<string>>($"api/User/GetUserRoles/{userId}");
		}

		// PUT: /api/User/UpdateUser
		public async Task UpdateUserAsync(UpdateUserDto userToUpdate)
		{
			AddAuthorizationHeader();
			var response = await _httpClient.PutAsJsonAsync("api/User/UpdateUser", userToUpdate);
			response.EnsureSuccessStatusCode();
		}

		// PUT: /api/User/UpdatePassword
		public async Task UpdatePasswordAsync(UpdatePasswordDTO passwordUpdate)
		{
			AddAuthorizationHeader();
			var response = await _httpClient.PutAsJsonAsync("api/User/UpdatePassword", passwordUpdate);
			response.EnsureSuccessStatusCode();
		}

		// GET: /api/User/GetAll
		public async Task<List<UserDto>> GetAllUsersAsync()
		{
			AddAuthorizationHeader();
			return await _httpClient.GetFromJsonAsync<List<UserDto>>("api/User/GetAll");
		}

		// GET: /odata/User
		public async Task<IEnumerable<SampleFE.Models.User>> GetUsersOdataAsync(string odataQuery = "")
		{
			AddAuthorizationHeader();
			// OData queries can be complex, so you often pass them as a string
			return await _httpClient.GetFromJsonAsync<IEnumerable<SampleFE.Models.User>>($"odata/User?{odataQuery}");
		}

		public async Task<IEnumerable<ProfileRoomBookingDto>> GetAllBookingFromUser(Guid userId)
		{
			AddAuthorizationHeader();
			return await _httpClient.GetFromJsonAsync<IEnumerable<ProfileRoomBookingDto>>($"api/Booking/GetBookingByUserId?userId={userId}");
		}

		public async Task<HttpResponseMessage> OrderService(ConfirmOrderModel model)
		{
			AddAuthorizationHeader();
			return await _httpClient.PostAsJsonAsync($"api/ServiceBooking/BookService", model);
		}


		// Image Methods //

		// GET: /api/Image/GetAll
		public async Task<IEnumerable<Models.DTOs.ImageDto>> GetAllImagesAsync()
		{
			AddAuthorizationHeader();
			return await _httpClient.GetFromJsonAsync<IEnumerable<Models.DTOs.ImageDto>>("api/Image/GetAll");
		}

		// GET: /api/Image/GetById/{imageId}
		public async Task<Models.DTOs.ImageDto> GetImageByIdAsync(int imageId)
		{
			AddAuthorizationHeader();
			return await _httpClient.GetFromJsonAsync<Models.DTOs.ImageDto>($"api/Image/GetById/{imageId}");
		}

		// POST: /api/Image/Create
		public async Task<Models.DTOs.ImageDto> CreateImageAsync(Models.DTOs.ImageDto imageToCreate)
		{
			AddAuthorizationHeader();
			var response = await _httpClient.PostAsJsonAsync("api/Image/Create", imageToCreate);
			response.EnsureSuccessStatusCode();
			return await response.Content.ReadFromJsonAsync<Models.DTOs.ImageDto>();
		}

		// PUT: /api/Image/Update/{imageId}
		public async Task UpdateImageAsync(int imageId, Models.DTOs.ImageDto imageToUpdate)
		{
			AddAuthorizationHeader();
			var response = await _httpClient.PutAsJsonAsync($"api/Image/Update/{imageId}", imageToUpdate);
			response.EnsureSuccessStatusCode();
		}

		// DELETE: /api/Image/Delete/{imageId}
		public async Task DeleteImageAsync(Guid imageId)
		{
			AddAuthorizationHeader();
			var response = await _httpClient.DeleteAsync($"api/Image/Delete/{imageId}");
			response.EnsureSuccessStatusCode();
		}

		// DELETE: /api/Image/DeleteByRoomId/{roomId}
		public async Task DeleteImageByRoomIdAsync(int roomId)
		{
			AddAuthorizationHeader();
			var response = await _httpClient.DeleteAsync($"api/Image/DeleteByRoomId/{roomId}");
			response.EnsureSuccessStatusCode();
		}

		// DELETE: /api/Image/DeleteByServiceId/{serviceId}
		public async Task DeleteImageByServiceIdAsync(int serviceId)
		{
			AddAuthorizationHeader();
			var response = await _httpClient.DeleteAsync($"api/Image/DeleteByServiceId/{serviceId}");
			response.EnsureSuccessStatusCode();
		}

		// GET: /api/Image/GetAllImagesOdata/odata/Image
		public async Task<IEnumerable<Models.DTOs.ImageDto>> GetAllImagesOdataAsync()
		{
			AddAuthorizationHeader();
			// Lưu ý: Phản hồi OData có thể có cấu trúc lồng nhau ({ "value": [...] }),
			// bạn có thể cần một lớp wrapper để deserialize.
			// Tuy nhiên, nếu endpoint chỉ trả về một mảng thuần túy, mã này sẽ hoạt động.
			return await _httpClient.GetFromJsonAsync<IEnumerable<Models.DTOs.ImageDto>>("api/Image/GetAllImagesOdata/odata/Image");
		}

		// GET: /api/Image/GetImagesByRoomId/{roomId}
		public async Task<IEnumerable<Models.DTOs.ImageDto>> GetImagesByRoomIdAsync(Guid roomId)
		{
			AddAuthorizationHeader();
			return await _httpClient.GetFromJsonAsync<IEnumerable<Models.DTOs.ImageDto>>($"api/Image/GetImagesByRoomId/{roomId}");
		}

		// GET: /api/Image/GetAllMB
		public async Task<IEnumerable<Models.DTOs.ImageDto>> GetAllImagesMBAsync()
		{
			AddAuthorizationHeader();
			return await _httpClient.GetFromJsonAsync<IEnumerable<Models.DTOs.ImageDto>>("api/Image/GetAllMB");
		}


		// Service Booking Method //
		// GET: /api/ServiceBooking/GetAllOrdersByUserId?userId={userId}
		public async Task<List<ServiceOrder>> GetAllOrdersByUserIdAsync(Guid userId)
		{
			AddAuthorizationHeader();
			var response = await _httpClient.GetAsync($"api/ServiceBooking/GetAllOrdersByUserId?userId={userId}");
			response.EnsureSuccessStatusCode();
			return await response.Content.ReadFromJsonAsync<List<ServiceOrder>>();
		}

		// PUT: /api/ServiceBooking/ApproveService
		public async Task ApproveServiceAsync(OrderApproveDto ordersToApprove)
		{
			AddAuthorizationHeader();
			var response = await _httpClient.PutAsJsonAsync("api/ServiceBooking/ApproveService", ordersToApprove);
			response.EnsureSuccessStatusCode();
		}

		// GET: /api/ServiceBooking/GetAllOrderByRoomBookingId?serviceOrderId={serviceOrderId}
		public async Task<List<ServiceOrder>> GetAllOrdersByRoomBookingIdAsync(Guid serviceOrderId)
		{
			AddAuthorizationHeader();
			var response = await _httpClient.GetAsync($"api/ServiceBooking/GetAllOrderByRoomBookingId?serviceOrderId={serviceOrderId}");
			response.EnsureSuccessStatusCode();
			return await response.Content.ReadFromJsonAsync<List<ServiceOrder>>();
		}

		// POST: /api/ServiceBooking/BookService
		public async Task<ServiceOrder> BookServiceAsync(OrderServiceCreateDto order)
		{
			AddAuthorizationHeader(); // Cần xác thực để lấy thông tin người dùng
			var response = await _httpClient.PostAsJsonAsync("api/ServiceBooking/BookService", order);			
			return await response.Content.ReadFromJsonAsync<ServiceOrder>();
		}


		// VN-PAY Service //

		// GET: /api/Booking/CreatePaymentUrl
		public async Task<string> CreatePaymentUrlAsync(double moneyToPay, string description)
		{
			AddAuthorizationHeader();			
			return await _httpClient.GetStringAsync($"api/Booking/CreatePaymentUrl?moneyToPay={moneyToPay}&description={HttpUtility.UrlEncode(description)}");
		}

		// GET: /api/Booking/Callback
		public async Task<HttpResponseMessage> Callback()
		{
			AddAuthorizationHeader();
			return await _httpClient.GetFromJsonAsync<HttpResponseMessage>("api/Booking/Callback");
		}
	}
}
