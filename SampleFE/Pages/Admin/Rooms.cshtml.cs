
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SampleFE.Models;
using SampleFE.Models.DTOs;
using SampleFE.Services;

namespace HotelBooking.WebApp.Pages.Admin;
public class RoomsModel : PageModel
{
	private readonly ApiClientService _apiClient;
	public IEnumerable<RoomDto> AllRooms { get; private set; }

	public RoomsModel(ApiClientService apiClient) => _apiClient = apiClient;

	public async Task OnGetAsync()
	{
		AllRooms = await _apiClient.GetAllRoomsODataAsync();
	}
}
//public class RoomsModel : PageModel
//{
//    private readonly MockDataService _data;
//    public List<Room> AllRooms { get; private set; }

//    public RoomsModel(MockDataService data) => _data = data;

//    public void OnGet() => AllRooms = _data.GetAllRooms();
//}
