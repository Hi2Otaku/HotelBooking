
using Microsoft.AspNetCore.Mvc.RazorPages;
using SampleFE.Models;
using SampleFE.Models.DTOs;
using SampleFE.Services;

namespace SampleFE.WebApp.Pages;

//public class IndexModel : PageModel
//{
//    private readonly MockDataService _data;
//    public List<Room> FeaturedRooms { get; private set; }

//    public IndexModel(MockDataService data) => _data = data;

//    public void OnGet()
//    {
//		FeaturedRooms = _data.GetAllRooms()
//							 .Where(r => r.IsAvailable)
//							 .Take(3)
//							 .ToList();
//	}
//}

public class IndexModel : PageModel
{
    private readonly ApiClientService _apiClient;
    public IEnumerable<RoomDto> FeaturedRooms { get; private set; } = new List<RoomDto>();

    public IndexModel(ApiClientService apiClient) => _apiClient = apiClient;

    public async Task OnGetAsync()
    {
        var allRooms = await _apiClient.GetAllRoomsAsync() ?? new List<RoomDto>();
        // The API has a GetTopRated endpoint which is perfect for this.
        FeaturedRooms = allRooms.OrderByDescending(r => r.AverageRating).Take(3);

        Console.WriteLine(User.Identity.IsAuthenticated);
        Console.WriteLine($"Customer: {User.IsInRole("Customer")}");
        Console.WriteLine($"Admin: {User.IsInRole("Admin")}");
    }
}