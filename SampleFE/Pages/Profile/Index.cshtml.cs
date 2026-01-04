
using HotelBookingAPI.Models.DTO.RoomBooking;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SampleFE.Models;
using SampleFE.Models.DTOs;
using SampleFE.Services;
using System.Security.Claims;

namespace HotelBooking.WebApp.Pages.Profile;


public class IndexModel : PageModel
{
	private readonly ApiClientService _apiClient;
	public User user = new();
	public List<ProfileRoomBookingDto> UserBookings { get; set; } = new();

	public IndexModel(ApiClientService apiClient)
	{
		_apiClient = apiClient;
	}
	public async Task OnGetAsync()
	{
		var userIdStr = User.FindFirstValue("userId");
		if (Guid.TryParse(userIdStr, out Guid userId))
		{
			string odataQuery = $"$filter=id eq {userId}";
			var result = await _apiClient.GetAllBookingFromUser(userId);
			UserBookings = result.ToList();
			var userResponse = await _apiClient.GetUsersOdataAsync(odataQuery);
			user = userResponse.FirstOrDefault();
		}
	}


	public async Task<IActionResult> OnPostConfirmOrder(ConfirmOrderModel model)
	{
		var result = await _apiClient.OrderService(model);
		TempData["SuccessMessage"] = "Service ordered successfully!";
		return RedirectToPage("Index");
	}
}