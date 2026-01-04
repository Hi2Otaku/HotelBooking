using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SampleFE.Models;
using SampleFE.Models.DTOs;
using SampleFE.Services;

namespace SampleFE.Pages.Admin
{
    //public class ReviewsModel : PageModel
    //{
    //    private readonly ApiClientService _apiClient;
    //    public IEnumerable<ReviewResponseDto> AllReviews { get; private set; }

    //    public ReviewsModel(ApiClientService apiClient) => _apiClient = apiClient;

    //public async Task OnGetAsync()
    //{
    //    AllReviews = await _apiClient.GetAllReviewsODataAsync() ?? new List<ReviewResponseDto>();
    //}

    //public async Task<IActionResult> OnPostDeleteAsync(Guid id)
    //{
    //    await _apiClient.DeleteReviewAsync(id);
    //    return RedirectToPage();
    //}

    public class ReviewsModel : PageModel
    {
        private readonly ApiClientService _apiClient;
        public IEnumerable<ReviewResponseDto> AllReviews { get; private set; }
        public IEnumerable<User> AllUser { get; set; }
        public IEnumerable<RoomDto> AllRoom { get; set; }

        public ReviewsModel(ApiClientService apiClient) => _apiClient = apiClient;

        public async Task OnGetAsync()
        {
            AllUser = await _apiClient.GetUsersOdataAsync();
            AllRoom = await _apiClient.GetAllRoomsODataAsync();
            AllReviews = await _apiClient.GetAllReviewsODataAsync($"$orderby=CreatedAt desc");
        }
        public string GetRoomNumber(Guid roomId)
        {
            string? roomNumber = AllRoom.Where(x => x.Id == roomId).Select(x => x.RoomNumber).FirstOrDefault(); //_data.GetRoomById(roomId)?.RoomNumber ?? "N/A";
            return (roomNumber == null)? "Default Room Number" : roomNumber;
        }
        public string GetUserName(Guid userId)
        {
            string? userNmae = AllUser.Where(x => x.Id == userId).Select(x => x.UserName).FirstOrDefault(); //_data.GetUserById(userId)?.UserName ?? "N/A";
            return (userNmae == null) ? "Default User Name" : userNmae;
        }
    }

}
