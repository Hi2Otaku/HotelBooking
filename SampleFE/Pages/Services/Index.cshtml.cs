using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SampleFE.Models;
using SampleFE.Models.DTOs;
using SampleFE.Services;

namespace SampleFE.Pages.Services
{
    public class IndexModel : PageModel
    {
        //private readonly MockDataService _data;
        private readonly ApiClientService _apiClient;
        public IEnumerable<ServiceDto> AvailableServices { get; private set; }

        public IndexModel(ApiClientService apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task OnGetAsync()
        {
            var services = await _apiClient.GetAllServicesODataAsync();
            AvailableServices = services.Where(x => x.IsAvailable == true).ToList();
        }

        
        //public void OnGet()
        //{
        //    // Only show services that are marked as available by the admin
        //    AvailableServices = _data.GetAllServices().Where(s => s.IsAvailable).ToList();
        //}
    }

}
