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
using static HotelBookingDesktop.Services.ImageService;

namespace HotelBookingDesktop.Services
{
    public class RoomService
    {
        private readonly IApiService _apiService;
        private readonly RoomTypeService _roomTypeService;

        public RoomService(IApiService apiService, RoomTypeService roomTypeService)
        {
            _apiService = apiService;
            _roomTypeService = roomTypeService;
        }

        public async Task<List<RoomDto>> GetAllRoomsAsync()
        {
            try
            {
                var response = await _apiService.GetAsync<List<RoomDto>>("Room/GetAll");
                var rooms = response ?? new List<RoomDto>();

                var roomTypes = await _roomTypeService.GetAllAsync();
                if (roomTypes == null || !roomTypes.Any()) return rooms;

                var roomTypeDict = roomTypes.ToDictionary(rt => rt.Id, rt => rt.Description);

                foreach (var room in rooms)
                {
                    if (room.RoomTypeId != Guid.Empty && roomTypeDict.ContainsKey(room.RoomTypeId))
                    {
                        room.RoomTypeName = roomTypeDict[room.RoomTypeId];
                    }
                    else
                    {
                        room.RoomTypeName = "Unknown Type";
                    }
                }

                return rooms;
            }
            catch (Exception ex)
            {
                return new List<RoomDto>();
            }
        }

        public async Task<List<RoomDto>> GetAllRoomsWithODataAsync()
        {
            try
            {
                var response = await _apiService.GetAsync<dynamic>("odata/Room");

                if (response == null)
                {
                    return new List<RoomDto>();
                }

                List<RoomDto> rooms = new();

                if (response is JsonElement jsonElement)
                {
                    if (jsonElement.TryGetProperty("value", out var valueProperty))
                    {
                        var roomsJson = valueProperty.GetRawText();
                        rooms = JsonSerializer.Deserialize<List<RoomDto>>(roomsJson, new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        }) ?? new List<RoomDto>();
                    }
                    else
                    {
                        var roomsJson = jsonElement.GetRawText();
                        rooms = JsonSerializer.Deserialize<List<RoomDto>>(roomsJson, new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        }) ?? new List<RoomDto>();
                    }
                }
                else if (response is List<RoomDto> directRooms)
                {
                    rooms = directRooms;
                }
                else
                {
                    var responseStr = response.ToString();

                    if (!string.IsNullOrEmpty(responseStr))
                    {
                        rooms = JsonSerializer.Deserialize<List<RoomDto>>(responseStr, new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        }) ?? new List<RoomDto>();
                    }
                }

                return rooms;
            }
            catch (Exception ex)
            {
                return new List<RoomDto>();
            }
        }

        public async Task<List<RoomDto>> SearchRoomsWithODataAsync(ODataFilterOptions filterOptions)
        {
            try
            {
                var filters = new List<string>();

                if (!string.IsNullOrWhiteSpace(filterOptions.RoomNumber))
                {
                    var roomNumber = filterOptions.RoomNumber.Replace("'", "''");
                    filters.Add($"contains(tolower(RoomNumber), tolower('{roomNumber}'))");
                }

                if (!string.IsNullOrWhiteSpace(filterOptions.RoomId))
                {
                    var roomId = filterOptions.RoomId.Replace("'", "''");
                    filters.Add($"contains(tolower(RoomId), tolower('{roomId}'))");
                }

                if (filterOptions.RoomTypeId.HasValue && filterOptions.RoomTypeId != Guid.Empty)
                {
                    filters.Add($"RoomTypeId eq {filterOptions.RoomTypeId.Value:D}");
                }

                if (filterOptions.MinPrice.HasValue)
                {
                    filters.Add($"PricePerNight ge {filterOptions.MinPrice.Value.ToString(CultureInfo.InvariantCulture)}");
                }

                if (filterOptions.MaxPrice.HasValue)
                {
                    filters.Add($"PricePerNight le {filterOptions.MaxPrice.Value.ToString(CultureInfo.InvariantCulture)}");
                }

                if (filterOptions.MinRating.HasValue)
                {
                    filters.Add($"AverageRating ge {filterOptions.MinRating.Value.ToString(CultureInfo.InvariantCulture)}");
                }

                if (filterOptions.IsAvailable.HasValue)
                {
                    filters.Add($"IsAvailable eq {filterOptions.IsAvailable.Value.ToString().ToLower()}");
                }

                if (filterOptions.MinCapacity.HasValue)
                {
                    filters.Add($"Capacity ge {filterOptions.MinCapacity.Value}");
                }

                if (filterOptions.MaxCapacity.HasValue)
                {
                    filters.Add($"Capacity le {filterOptions.MaxCapacity.Value}");
                }

                if (!string.IsNullOrWhiteSpace(filterOptions.Description))
                {
                    var description = filterOptions.Description.Replace("'", "''");
                    filters.Add($"contains(tolower(Description), tolower('{description}'))");
                }

                var queryBuilder = new StringBuilder("odata/Room");

                if (filters.Any())
                {
                    var filterQuery = string.Join(" and ", filters);
                    queryBuilder.Append($"?$filter={filterQuery}");
                }

                var endpoint = queryBuilder.ToString();

                var response = await _apiService.GetAsync<dynamic>(endpoint);

                if (response == null)
                {
                    return new List<RoomDto>();
                }

                List<RoomDto> rooms = new();

                if (response is JsonElement jsonElement)
                {
                    if (jsonElement.TryGetProperty("value", out var valueProperty))
                    {
                        var roomsJson = valueProperty.GetRawText();
                        rooms = JsonSerializer.Deserialize<List<RoomDto>>(roomsJson, new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        }) ?? new List<RoomDto>();
                    }
                    else
                    {
                        var roomsJson = jsonElement.GetRawText();
                        rooms = JsonSerializer.Deserialize<List<RoomDto>>(roomsJson, new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        }) ?? new List<RoomDto>();
                    }
                }
                else if (response is List<RoomDto> directRooms)
                {
                    rooms = directRooms;
                }

                return rooms;
            }
            catch (Exception ex)
            {
                return new List<RoomDto>();
            }
        }

        public async Task<List<RoomDto>> SearchRoomsWithODataAsync_Alternative(ODataFilterOptions filterOptions)
        {
            try
            {
                var filters = new List<string>();

                if (!string.IsNullOrWhiteSpace(filterOptions.RoomNumber))
                {
                    var roomNumber = filterOptions.RoomNumber.Replace("'", "''");
                    filters.Add($"contains(RoomNumber, '{roomNumber}')");
                }

                if (filterOptions.RoomTypeId.HasValue && filterOptions.RoomTypeId != Guid.Empty)
                {
                    filters.Add($"RoomTypeId eq {filterOptions.RoomTypeId.Value}");
                }

                if (filterOptions.MinPrice.HasValue)
                {
                    filters.Add($"PricePerNight ge {filterOptions.MinPrice.Value}");
                }

                if (filterOptions.MaxPrice.HasValue)
                {
                    filters.Add($"PricePerNight le {filterOptions.MaxPrice.Value}");
                }

                if (filterOptions.MinRating.HasValue)
                {
                    filters.Add($"AverageRating ge {filterOptions.MinRating.Value}");
                }

                if (filterOptions.IsAvailable.HasValue)
                {
                    filters.Add($"IsAvailable eq {filterOptions.IsAvailable.Value.ToString().ToLower()}");
                }

                if (filterOptions.WithRatingOnly)
                {
                    filters.Add("AverageRating gt 0");
                }

                if (filterOptions.MinCapacity.HasValue)
                {
                    filters.Add($"Capacity ge {filterOptions.MinCapacity.Value}");
                }

                if (filterOptions.MaxCapacity.HasValue)
                {
                    filters.Add($"Capacity le {filterOptions.MaxCapacity.Value}");
                }

                if (!string.IsNullOrWhiteSpace(filterOptions.Description))
                {
                    var description = filterOptions.Description.Replace("'", "''");
                    filters.Add($"contains(Description, '{description}')");
                }

                var endpoint = "odata/Room";

                if (filters.Any())
                {
                    var filterQuery = string.Join(" and ", filters);
                    endpoint = $"odata/Room?$filter={Uri.EscapeDataString(filterQuery)}";
                }

                var response = await _apiService.GetAsync<dynamic>(endpoint);

                if (response == null)
                {
                    return new List<RoomDto>();
                }

                List<RoomDto> rooms = new();

                if (response is JsonElement jsonElement)
                {
                    if (jsonElement.TryGetProperty("value", out var valueProperty))
                    {
                        var roomsJson = valueProperty.GetRawText();
                        rooms = JsonSerializer.Deserialize<List<RoomDto>>(roomsJson, new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        }) ?? new List<RoomDto>();
                    }
                    else
                    {
                        var roomsJson = jsonElement.GetRawText();
                        rooms = JsonSerializer.Deserialize<List<RoomDto>>(roomsJson, new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        }) ?? new List<RoomDto>();
                    }
                }
                else if (response is List<RoomDto> directRooms)
                {
                    rooms = directRooms;
                }

                return rooms;
            }
            catch (Exception ex)
            {
                return new List<RoomDto>();
            }
        }

        public async Task<List<RoomDto>> SearchRoomsWithAdvancedODataAsync(
            string? filter = null,
            string? orderBy = null,
            int? top = null,
            int? skip = null,
            string? select = null)
        {
            try
            {
                var queryParams = new List<string>();

                if (!string.IsNullOrWhiteSpace(filter))
                {
                    queryParams.Add($"$filter={HttpUtility.UrlEncode(filter)}");
                }

                if (!string.IsNullOrWhiteSpace(orderBy))
                {
                    queryParams.Add($"$orderby={HttpUtility.UrlEncode(orderBy)}");
                }

                if (top.HasValue)
                {
                    queryParams.Add($"$top={top.Value}");
                }

                if (skip.HasValue)
                {
                    queryParams.Add($"$skip={skip.Value}");
                }

                if (!string.IsNullOrWhiteSpace(select))
                {
                    queryParams.Add($"$select={HttpUtility.UrlEncode(select)}");
                }

                var queryString = queryParams.Any() ? "?" + string.Join("&", queryParams) : "";
                var endpoint = $"odata/Room{queryString}";

                var response = await _apiService.GetAsync<List<RoomDto>>(endpoint);
                return response ?? new List<RoomDto>();
            }
            catch (Exception)
            {
                return new List<RoomDto>();
            }
        }

        public async Task<List<RoomTypeDto>> GetRoomTypesAsync()
        {
            try
            {
                var roomTypes = await _roomTypeService.GetAllAsync();
                return roomTypes;
            }
            catch (Exception ex)
            {
                return new List<RoomTypeDto>();
            }
        }

        public async Task<RoomDto?> GetByIdAsync(Guid roomId)
        {
            try
            {
                var response = await _apiService.GetAsync<RoomDto>($"Room/GetById/{roomId}");
                return response;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public async Task<RoomDto?> GetByIdWithRatingAsync(Guid roomId)
        {
            try
            {
                var response = await _apiService.GetAsync<RoomDto>($"Room/GetWithRating/{roomId}");
                if (response != null)
                {
                    return response;
                }

                var basicRoom = await GetByIdAsync(roomId);
                return basicRoom;
            }
            catch (Exception)
            {
                return null;
            }
        }
        public async Task<bool> CreateRoomAsync(CreateRoomDto dto)
        {
            try
            {
                await _apiService.PostAsync<object>("Room/Create", dto); return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> UpdateRoomAsync(Guid roomId, UpdateRoomDto dto)
        {
            try
            {
                await _apiService.PutAsync<object>($"Room/Update?roomId={roomId}", dto);
                return true;
            }
            catch
            {
                return true;
            }
        }

        public async Task<bool> DeleteRoomAsync(Guid roomId)
        {
            try
            {
                await _apiService.DeleteAsync($"Room/Delete?roomId={roomId}");
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<List<RoomLiteVM>> GetAllRoomsLite()
        {
            var result = await _apiService.GetAsync<ApiResponse<List<RoomLiteVM>>>($"Room/GetAllRoomsLite");
            return result.Value!;
        }
    }
}