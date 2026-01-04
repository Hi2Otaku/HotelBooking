using Microsoft.AspNetCore.Mvc.RazorPages;
using SampleFE.Models;
using SampleFE.Models.DTOs;
using SampleFE.Services;
using System.Runtime.CompilerServices;

namespace HotelBooking.WebApp.Pages.Admin;

public class IndexModel : PageModel
{
    //private readonly mockdataservice _data;
    private readonly ApiClientService _apiClient;
    public int TotalBookings { get; set; }
    public int TotalRooms { get; set; }
    public int AvailableRooms { get; set; }
    public int OccupiedRooms { get; set; }
    public IEnumerable<User> AllUser { get; set; }
    public IEnumerable<RoomDto> AllRoom { get; set; }
    public List<RoomBookingDto> RecentBookings { get; set; } = new();

    public IndexModel(ApiClientService apiClient) => _apiClient = apiClient;

    public async Task OnGetAsync()
    {
        AllUser = await _apiClient.GetUsersOdataAsync();
        AllRoom = await _apiClient.GetAllRoomsODataAsync();

        var bookingResult = await _apiClient.GetAllRoomBookingsODataAsync("$count=true");
        TotalBookings = bookingResult?.Count() ?? 0;

        var roomsResult = await _apiClient.GetAllRoomsODataAsync("$count=true&orderby=CreatedAt desc");
        TotalRooms = roomsResult?.Count() ?? 0;

        var rooms = await _apiClient.GetAllRoomsODataAsync();
        AvailableRooms = rooms.Count(r => r.IsAvailable);
        OccupiedRooms = TotalRooms - AvailableRooms;

        RecentBookings = bookingResult.Take(5).ToList();
    }

    public string GetRoomNumber(Guid roomId) => AllRoom.Where(x => x.Id == roomId).Select(x => x.RoomNumber).FirstOrDefault();  //_data.GetRoomById(roomId)?.RoomNumber ?? "N/A";
    public string GetUserName(Guid userId) => AllUser.Where(x => x.Id == userId).Select(x => x.UserName).FirstOrDefault(); //_data.GetUserById(userId)?.UserName ?? "N/A";
}

//public class IndexModel : PageModel
//{
//	private readonly ApiClientService _apiClient;

//	public int TotalBookings { get; set; }
//	public int TotalRooms { get; set; }
//	public int TotalUsers { get; set; }

//	public IndexModel(ApiClientService apiClient) => _apiClient = apiClient;

//    public async Task OnGetAsync()
//    {
//        var bookingsResult = await _apiClient.GetPagedBookingsAsync(1, 1);
//        TotalBookings = bookingsResult?.RowCount ?? 0;

//        var roomsResult = await _apiClient.GetAllRoomsODataAsync("$count=true");
//        TotalRooms = roomsResult?.Count() ?? 0; // OData count is handled differently

//        var usersResult = await _apiClient.GetPagedUsersAsync(1, 1);
//        TotalUsers = usersResult?.RowCount ?? 0;
//    }
//}