using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using SampleFE.Models;
using SampleFE.Models.DTOs;
using SampleFE.Services;
using System.ComponentModel.DataAnnotations;
using HotelBookingAPI.Models.DTO;

namespace SampleFE.Pages.Admin
{
    //public class AddRoomModel : PageModel
    //{
    //    private readonly ApiClientService _apiClient;
    //    public AddRoomModel(ApiClientService apiClient) => _apiClient = apiClient;

    //    [BindProperty]
    //    public CreateRoomDto Input { get; set; }
    //    public SelectList RoomTypeOptions { get; set; }

    //    public async Task OnGetAsync()
    //    {
    //        var roomTypes = await _apiClient.GetAllRoomTypesAsync() ?? new List<RoomTypeDto>(); 
    //        RoomTypeOptions = new SelectList(roomTypes, "Id", "Description");
    //    }

    //    public async Task<IActionResult> OnPostAsync()
    //    {
    //        if (!ModelState.IsValid)
    //        {
    //            await OnGetAsync(); // Repopulate dropdown
    //            return Page();
    //        }

    //        var response = await _apiClient.CreateRoomAsync(Input);

    //        if (response.IsSuccessStatusCode)
    //        {
    //            return RedirectToPage("/Admin/Rooms");
    //        }

    //        ModelState.AddModelError(string.Empty, "Error creating room.");
    //        await OnGetAsync();
    //        return Page();
    //    }
    //}
    public class AddRoomModel : PageModel
    {
        //private readonly MockDataService _data;
        private readonly ApiClientService _apiClient;

        [BindProperty]
        public Models.DTOs.CreateRoomDto Input { get; set; }

        [BindProperty]
        public List<ServiceViewModel> AvailableServices { get; set; }

        public SelectList RoomTypeOptions { get; set; }

        public class ServiceViewModel
        {
            public Guid Id { get; set; }
            public string Name { get; set; }
            public bool IsSelected { get; set; }
        }

        public AddRoomModel(ApiClientService apiClient) => _apiClient = apiClient;



        public async Task OnGetAsync()
        {
            RoomTypeOptions = new SelectList(await _apiClient.GetAllRoomTypesAsync(), nameof(RoomType.Id), nameof(RoomType.Description));
            var allServices = await _apiClient.GetAllServicesODataAsync();            

            AvailableServices = allServices
                .Where(x => x.IsAvailable == true)
                .Select(s => new ServiceViewModel
            {
                Id = s.Id,
                Name = s.Name,
                IsSelected = false
            }).ToList();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            ModelState.Remove(ModelState.Keys.FirstOrDefault(x => x.Contains("RoomId")));
            if (!ModelState.IsValid)
            {
                RoomTypeOptions = new SelectList(await _apiClient.GetAllRoomTypesAsync(), nameof(RoomType.Id), nameof(RoomType.Description));
                return Page();
            }

            var newRoom = new Models.DTOs.CreateRoomDto
            {
                RoomNumber = Input.RoomNumber,
                RoomId = Input.RoomNumber,
                RoomTypeId = Input.RoomTypeId,
                Capacity = Input.Capacity,
                PricePerNight = Input.PricePerNight,
                Description = Input.Description,
                IsAvailable = Input.IsAvailable
            };

            var listRoom = await _apiClient.GetAllRoomsAsync();

            if (listRoom.Any(x => x.RoomNumber == Input.RoomNumber))
            {
                ModelState.AddModelError(string.Empty, "Room number had been used.");
                return Page();
            }

            await _apiClient.CreateRoomAsync(newRoom);            

			var createdRoom = listRoom
                .OrderByDescending(r => r.CreatedAt)
                .FirstOrDefault(r => r.RoomNumber == Input.RoomNumber);

            var assignedServices = new ServicesRoomDto();
            assignedServices.RoomId = createdRoom.Id;
			foreach (var service in AvailableServices)
            {
                if (service.IsSelected == true)
                {
					assignedServices.SelectedServiceIds.Add(service.Id);
				}                
            }

            await _apiClient.AssignServicesToRoomAsync(assignedServices);

            return RedirectToPage("/Admin/Rooms");
        }
    }
}
