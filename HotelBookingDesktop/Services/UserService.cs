using CloudinaryDotNet;
using HotelBookingAPI.Models.Entities;
using HotelBookingDesktop.Extensions;
using HotelBookingDesktop.Interfaces;
using HotelBookingDesktop.Models.DTO;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace HotelBookingDesktop.Services
{
    public class UserService(IApiService apiService)
    {
        private readonly IApiService _apiService = apiService;

        public async Task<List<UserDto>> GetAllUsersAsync()
        {
            var raw = await _apiService.GetAsync<List<UserProfileDto>>("User/GetAll");
            return [.. raw.Select(u => new UserDto
            {
                Id = u.Id,
                Username = u.Username,
                Email = u.Email,
                LastActive = u.LastActive
            })];
        }

        public async Task<UserDto?> GetUserByUsernameAsync(string username)
        {
            var response = await _apiService.GetAsync<User>($"User/GetUserByUsername?username={username}");

            if (response == null)
                return null;

            return new UserDto
            {
                Id = response.Id,
                Username = response.UserName,
                Email = response.Email,
                LastActive = response.LastActive
            };
        }

        public async Task<UserDto?> GetUserByEmailAsync(string email)
        {
            var response = await _apiService.GetAsync<User>($"User/GetUserByEmail?email={email}");

            if (response == null)
                return null;

            return new UserDto
            {
                Id = response.Id,
                Username = response.UserName,
                Email = response.Email,
                LastActive = response.LastActive
            };
        }

        public async Task<UserProfileDto> GetProfileDetailsAsync(Guid id)
        {
            var profile = await _apiService.GetAsync<UserProfileDto>($"User/GetAccountDetails?userId={id}");

            return profile ?? throw new Exception("Failed to fetch user profile");
        }

        public async Task<bool> UpdateUserAsync(UpdateUserDto dto)
        {
            var response = await _apiService.PutAsync<HttpResponseMessage>("User/UpdateUser", dto);

            if (!response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                throw new Exception($"Update failed: {response.StatusCode} - {content}");
            }

            return true;
        }
    }
}
