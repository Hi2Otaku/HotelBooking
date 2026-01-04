using HotelBookingAPI.Models.DTO;
using HotelBookingAPI.Models.DTO.RoomBooking;
using HotelBookingAPI.Models.Entities;
using HotelBookingDesktop.Extensions;
using HotelBookingDesktop.Interfaces;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace HotelBookingDesktop.Services
{
	public class BookingService
	{
		private readonly IApiService _apiService;

		public BookingService(IApiService apiService)
		{
			_apiService = apiService;
		}

		public async Task<List<RoomBooking>> GetAllBookingsAsync()
		{
			// Sử dụng OData endpoint để lấy danh sách
			var response = await _apiService.GetAsync<List<RoomBooking>>("Booking/GetAll");
			return response.ToList();
		}

		public async Task<RoomBookingDto> CreateBookingAsync(RoomBookingDto bookingDto)
		{
			// API của bạn trả về đối tượng vừa tạo, nên dùng PostAsync<TIn, TOut>
			// Giả sử API endpoint là "api/Bookings"
			return await _apiService.PostAsync<RoomBookingDto>("Booking/Create", bookingDto);
		}

		public async Task<JsonValue> UpdateBookingAsync(Guid bookingId, UpdateRoomBookingDto bookingDto)
		{
			// Tương tự, dùng PutAsync
			return await _apiService.PutAsync<JsonValue>($"Booking/Update/{bookingId}", bookingDto);
		}
	}
}
