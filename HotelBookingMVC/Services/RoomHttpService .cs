using HotelBookingAPI.Models.DTO;
using HotelBookingMVC.ViewModels;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace HotelBookingMVC.Services
{
    public class RoomHttpService(HttpClient httpClient, IConfiguration configuration)
    {
        private readonly HttpClient _httpClient = httpClient;
        private readonly string _baseUrl = configuration["ApiSettings:BaseUrl"] ?? "https://localhost:7019";
        private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

        public async Task<RoomListWithCount> GetRoomsWithCountAsync(
            int page = 1, int pageSize = 10, string? filterBy = null,
            string? searchTerm = null, string sortBy = "roomnumber", string sortOrder = "asc")
        {
            var filter = BuildODataFilter(filterBy, searchTerm);
            var totalCount = await GetCountAsync(filter);
            var rooms = await GetRoomsAsync(page, pageSize, filter, sortBy, sortOrder);
            return new RoomListWithCount { Rooms = rooms, TotalCount = totalCount };
        }

        public async Task<RoomDto?> GetRoomByIdAsync(Guid roomId)
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/api/Room/GetWithRating/{roomId}");
            return response.IsSuccessStatusCode
                ? JsonSerializer.Deserialize<RoomDto>(await response.Content.ReadAsStringAsync(), JsonOptions)
                : null;
        }

        public async Task<bool> CreateRoomAsync(RoomAddVM data)
        {
            var response = await _httpClient.PostAsync($"{_baseUrl}/api/Room/Create", CreateJsonContent(data));
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateRoomAsync(Guid roomId, RoomEditVM data)
        {
            var response = await _httpClient.PutAsync($"{_baseUrl}/api/Room/Update?roomId={roomId}", CreateJsonContent(data));
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteRoomAsync(Guid roomId)
        {
            var response = await _httpClient.DeleteAsync($"{_baseUrl}/api/Room/Delete?roomId={roomId}");
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateRoomAvailabilityAsync(Guid roomId, bool isAvailable)
        {
            var content = new StringContent(JsonSerializer.Serialize(new { IsAvailable = isAvailable }),
                System.Text.Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"{_baseUrl}/api/Room/UpdateAvailability?roomId={roomId}", content);
            return response.IsSuccessStatusCode;
        }

        public async Task<List<RoomTypeDto>> GetRoomTypesAsync()
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/api/RoomType/GetAll");
            if (!response.IsSuccessStatusCode) return new List<RoomTypeDto>();

            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<RoomTypeDto>>(content, JsonOptions) ?? new List<RoomTypeDto>();
        }

        private async Task<int> GetCountAsync(string filter)
        {
            var countUrl = $"{_baseUrl}/odata/Room/$count";
            if (!string.IsNullOrEmpty(filter))
                countUrl += $"?$filter={Uri.EscapeDataString(filter)}";

            var response = await _httpClient.GetAsync(countUrl);
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                if (int.TryParse(content.Trim(), out int count))
                    return count;
            }

            return await GetCountFallback(filter);
        }

        private async Task<List<RoomDto>> GetRoomsAsync(int page, int pageSize, string filter, string sortBy, string sortOrder)
        {
            var queryParams = new List<string>
            {
                $"$skip={Math.Max(0, (page - 1) * pageSize)}",
                $"$top={pageSize}"
            };

            if (!string.IsNullOrEmpty(filter))
                queryParams.Add($"$filter={Uri.EscapeDataString(filter)}");

            var orderBy = BuildOrderBy(sortBy, sortOrder);
            if (!string.IsNullOrEmpty(orderBy))
                queryParams.Add($"$orderby={Uri.EscapeDataString(orderBy)}");

            var response = await _httpClient.GetAsync($"{_baseUrl}/odata/Room?{string.Join("&", queryParams)}");
            return response.IsSuccessStatusCode ? DeserializeRooms(await response.Content.ReadAsStringAsync()) : new List<RoomDto>();
        }

        private async Task<int> GetCountFallback(string filter)
        {
            try
            {
                var queryParams = new List<string> { "$select=RoomId" };
                if (!string.IsNullOrEmpty(filter))
                    queryParams.Add($"$filter={Uri.EscapeDataString(filter)}");

                var response = await _httpClient.GetAsync($"{_baseUrl}/odata/Room?{string.Join("&", queryParams)}");
                if (!response.IsSuccessStatusCode) return 0;

                var content = await response.Content.ReadAsStringAsync();
                return TryDeserializeCount(content);
            }
            catch { return 0; }
        }

        private static int TryDeserializeCount(string content)
        {
            try
            {
                var standardResponse = JsonSerializer.Deserialize<ODataStandardResponse<object>>(content, JsonOptions);
                return standardResponse?.Value?.Count ?? 0;
            }
            catch
            {
                try
                {
                    var customResponse = JsonSerializer.Deserialize<ODataResponse<object>>(content, JsonOptions);
                    return customResponse?.Value?.Count ?? 0;
                }
                catch
                {
                    var directList = JsonSerializer.Deserialize<List<object>>(content, JsonOptions);
                    return directList?.Count ?? 0;
                }
            }
        }

        private static List<RoomDto> DeserializeRooms(string content)
        {
            try
            {
                var standardResponse = JsonSerializer.Deserialize<ODataStandardResponse<RoomDto>>(content, JsonOptions);
                if (standardResponse?.Value != null) return standardResponse.Value;
            }
            catch { }

            try
            {
                var customResponse = JsonSerializer.Deserialize<ODataResponse<RoomDto>>(content, JsonOptions);
                if (customResponse?.Value != null) return customResponse.Value;
            }
            catch { }

            try
            {
                return JsonSerializer.Deserialize<List<RoomDto>>(content, JsonOptions) ?? new List<RoomDto>();
            }
            catch { return new List<RoomDto>(); }
        }

        private static string BuildOrderBy(string sortBy, string sortOrder)
        {
            if (string.IsNullOrEmpty(sortBy)) return string.Empty;

            var field = sortBy.ToLower() switch
            {
                "roomnumber" => "RoomNumber",
                "roomid" => "RoomId",
                "capacity" => "Capacity",
                "price" => "PricePerNight",
                "available" => "IsAvailable",
                "rating" => "AverageRating",
                "reviews" => "TotalReviews",
                _ => "RoomNumber"
            };

            var direction = sortOrder?.ToLower() == "desc" ? "desc" : "asc";
            return $"{field} {direction}";
        }

        private static string BuildODataFilter(string? filterBy, string? searchTerm)
        {
            if (string.IsNullOrEmpty(filterBy) || string.IsNullOrEmpty(searchTerm))
                return string.Empty;

            return filterBy.ToLower() switch
            {
                "roomnumber" => $"contains(tolower(RoomNumber), '{searchTerm.ToLower()}')",
                "roomid" => $"contains(tolower(RoomId), '{searchTerm.ToLower()}')",
                "description" => $"contains(tolower(Description), '{searchTerm.ToLower()}')",
                "available" => $"IsAvailable eq {(searchTerm.ToLower() == "true" ? "true" : "false")}",
                "capacity" => int.TryParse(searchTerm, out int capacity) ? $"Capacity eq {capacity}" : string.Empty,
                "minprice" => decimal.TryParse(searchTerm, out decimal minPrice) ? $"PricePerNight ge {minPrice}" : string.Empty,
                "maxprice" => decimal.TryParse(searchTerm, out decimal maxPrice) ? $"PricePerNight le {maxPrice}" : string.Empty,
                "minrating" => double.TryParse(searchTerm, out double minRating) ? $"AverageRating ge {minRating}" : string.Empty,
                "roomtype" => $"contains(tolower(RoomTypeName), '{searchTerm.ToLower()}')",
                _ => string.Empty
            };
        }

        private static StringContent CreateJsonContent(object data) =>
            new(JsonSerializer.Serialize(data), System.Text.Encoding.UTF8, "application/json");

        public class ODataStandardResponse<T>
        {
            public List<T> Value { get; set; } = new();
            [JsonPropertyName("@odata.count")]
            public int? Count { get; set; }
        }

        public class ODataResponse<T>
        {
            public List<T> Value { get; set; } = new();
            public int Count { get; set; }
        }

        public class RoomListWithCount
        {
            public List<RoomDto> Rooms { get; set; } = new();
            public int TotalCount { get; set; }
        }
    }
}