using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using SampleFE.Models;
using SampleFE.Models.DTOs;
using SampleFE.Services;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace SampleFE.Pages.Admin
{
    //public class EditRoomModel : PageModel
    //{
    //	private readonly ApiClientService _apiClient;
    //	public EditRoomModel(ApiClientService apiClient) => _apiClient = apiClient;

    //	[BindProperty]
    //	public UpdateRoomDto Input { get; set; }

    //	[BindProperty(SupportsGet = true)]
    //	public Guid Id { get; set; }

    //	public SelectList RoomTypeOptions { get; set; }

    //	public async Task<IActionResult> OnGetAsync()
    //	{
    //		var room = await _apiClient.GetRoomByIdAsync(Id);
    //		if (room == null) return NotFound();

    //		Input = new UpdateRoomDto
    //		{
    //			RoomNumber = room.RoomNumber,
    //			Capacity = room.Capacity,
    //			PricePerNight = room.PricePerNight,
    //			Description = room.Description,
    //			RoomTypeId = room.RoomType.Id
    //		};

    //		var roomTypes = await _apiClient.GetAllRoomTypesAsync() ?? new List<RoomTypeDto>();
    //		RoomTypeOptions = new SelectList(roomTypes, "Id", "Description", room.RoomType.Id);

    //		return Page();
    //	}

    //	public async Task<IActionResult> OnPostAsync()
    //	{
    //		if (!ModelState.IsValid)
    //		{
    //			await OnGetAsync();
    //			return Page();
    //		}

    //		var response = await _apiClient.UpdateRoomAsync(Id, Input);
    //		if (response.IsSuccessStatusCode)
    //		{
    //			return RedirectToPage("/Admin/Rooms");
    //		}

    //		ModelState.AddModelError(string.Empty, "Error updating room.");
    //		await OnGetAsync();
    //		return Page();
    //	}
    //}
    public class EditRoomModel : PageModel
    {
        private readonly ApiClientService _apiClient;

        public EditRoomModel(ApiClientService apiClient)
        {
            _apiClient = apiClient;
        }

        [BindProperty]
        public UpdateRoomDto Input { get; set; }
        [BindProperty]
        public List<ServiceViewModel> AvailableServices { get; set; }
        [BindProperty]
        public Guid roomId { get; set; }
        public SelectList RoomTypeOptions { get; set; }
        public class ServiceViewModel
        {
            public Guid Id { get; set; }
            public string Name { get; set; }
            public bool IsSelected { get; set; }
        }

        public async Task<IActionResult> OnGetAsync(Guid id)
        {
            var rooms = await _apiClient.GetAllRoomsODataAsync($"$filter=id eq {id}");

            var room = rooms.FirstOrDefault();
            if (room == null)
            {
                return NotFound();
            }

            roomId = room.Id;

            Input = new UpdateRoomDto
            {
                RoomId = room.RoomId,
                RoomNumber = room.RoomNumber,
                RoomTypeId = room.RoomTypeId,
                Capacity = room.Capacity,
                PricePerNight = room.PricePerNight,
                Description = room.Description,
                IsAvailable = room.IsAvailable
            };
            
            var allServices = await _apiClient.GetAllServicesODataAsync();
            var assignedServices = room.Services ?? new List<ServiceDto>();            

            AvailableServices = allServices
				.Where(x => x.IsAvailable == true)
				.Select(s => new ServiceViewModel
            {
                Id = s.Id,
                Name = s.Name,
                IsSelected = assignedServices.Any(assigned => assigned.Id == s.Id)
            }).ToList();

            RoomTypeOptions = new SelectList(await _apiClient.GetAllRoomTypesAsync(), nameof(RoomType.Id), nameof(RoomType.Description));
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                RoomTypeOptions = new SelectList(await _apiClient.GetAllRoomTypesAsync(), nameof(RoomType.Id), nameof(RoomType.Description));
                return Page();
            }

            UpdateRoomDto roomToUpdate = new UpdateRoomDto
            {
                RoomId = Input.RoomId,
                RoomNumber = Input.RoomNumber,
                RoomTypeId = Input.RoomTypeId,
                Capacity = Input.Capacity,
                PricePerNight = Input.PricePerNight,
                Description = Input.Description,
                IsAvailable = Input.IsAvailable
            };

            await _apiClient.UpdateRoomAsync(roomId, roomToUpdate);

            var selectedServiceIds = AvailableServices.Where(s => s.IsSelected).Select(s => s.Id).ToList();

            var servicesRoomDto = new HotelBookingAPI.Models.DTO.ServicesRoomDto
			{
				RoomId = roomId,
				SelectedServiceIds = selectedServiceIds
			};

            await _apiClient.AssignServicesToRoomAsync(servicesRoomDto);                          

            return RedirectToPage("/Admin/Rooms");
        }
    }
}