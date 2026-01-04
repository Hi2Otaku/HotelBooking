using Microsoft.AspNetCore.Mvc.RazorPages;
using SampleFE.Models;
using SampleFE.Models.DTOs;
using SampleFE.Services;

namespace HotelBooking.WebApp.Pages.Admin;

public class UsersModel : PageModel
{
    private readonly ApiClientService _apiClient;
    public List<UserDto> AllUsers { get; set; } = new List<UserDto>();

    public UsersModel(ApiClientService apiClient) => _apiClient = apiClient;

    public async Task OnGetAsync()
    {
        var users = await _apiClient.GetUsersOdataAsync("$orderby=UserName asc");
        foreach (var user in users){
            var userDto = new UserDto();
            userDto.Id = user.Id;
            userDto.UserName = user.UserName;
            userDto.LastActive = user.LastActive;
            userDto.Email = user.Email;
            userDto.Roles = await _apiClient.GetUserRole(userDto.Id);

            AllUsers.Add(userDto);
        }
    }
}
//public class UsersModel : PageModel
//{
//    private readonly MockDataService _data;
//    public List<User> AllUsers { get; private set; }

//    public UsersModel(MockDataService data) => _data = data;

//    public void OnGet() => AllUsers = _data.GetAllUsers();
//}