using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SampleFE.Models;
using SampleFE.Models.DTOs;
using SampleFE.Services;

namespace SampleFE.Pages.Admin
{
    //public class ServicesModel : PageModel
    //{
    //    private readonly ApiClientService _apiClient;
    //    public IEnumerable<ServiceDto> AllServices { get; private set; }

    //    public ServicesModel(ApiClientService apiClient) => _apiClient = apiClient;

    //    public async Task OnGetAsync()
    //    {
    //        AllServices = await _apiClient.GetAllServicesAsync() ?? new List<ServiceDto>();
    //    }

    //    public async Task<IActionResult> OnPostDeleteAsync(Guid id)
    //    {
    //        await _apiClient.DeleteServiceAsync(id);
    //        return RedirectToPage();
    //    }
    //}

    public class ServicesModel : PageModel
    {
        private readonly ApiClientService _apiClient;
        public IEnumerable<ServiceDto> AllServices { get; private set; }

        public ServicesModel(ApiClientService apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task OnGetAsync()
        {
            AllServices = await _apiClient.GetAllServicesODataAsync();
        }
    }

}
