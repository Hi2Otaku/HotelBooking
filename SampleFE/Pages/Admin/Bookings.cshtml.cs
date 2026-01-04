using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SampleFE.Models;
using SampleFE.Models.DTOs;
using SampleFE.Services;
using System.Linq.Dynamic.Core;

namespace SampleFE.Pages.Admin
{

    //public class BookingsModel : PageModel
    //{
    //    private readonly ApiClientService _apiClient;
    //    public PagedResult<RoomBookingDto> PagedResult { get; set; }

    //    public BookingsModel(ApiClientService apiClient) => _apiClient = apiClient;

    //    public async Task OnGetAsync(int page = 1)
    //    {
    //        PagedResult = await _apiClient.GetPagedBookingsAsync(page) ?? new PagedResult<RoomBookingDto>();
    //    }

    //    public async Task<IActionResult> OnPostDeleteAsync(Guid id)
    //    {
    //        await _apiClient.DeleteBookingAsync(id);
    //        return RedirectToPage();
    //    }
    //}

    public class BookingsModel : PageModel
    {
        //private readonly MockDataService _data;
        private readonly ApiClientService _apiClient;
        public IEnumerable<RoomBookingDto> AllBookings { get; set; }
        public IEnumerable<User> AllUser { get; set; }
        public IEnumerable<RoomDto> AllRoom { get; set; }

        public BookingsModel(ApiClientService apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task OnGetAsync()
        {
            AllUser = await _apiClient.GetUsersOdataAsync();
            AllRoom = await _apiClient.GetAllRoomsODataAsync();

            AllBookings = await _apiClient.GetAllRoomBookingsODataAsync();
        }

        public string GetRoomNumber(Guid roomId) => AllRoom.Where(x => x.Id == roomId).Select(x => x.RoomNumber).FirstOrDefault();  //_data.GetRoomById(roomId)?.RoomNumber ?? "N/A";
        public string GetUserName(Guid userId) => AllUser.Where(x => x.Id == userId).Select(x => x.UserName).FirstOrDefault(); //_data.GetUserById(userId)?.UserName ?? "N/A";
    }
}
