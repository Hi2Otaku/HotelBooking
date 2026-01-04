using HotelBookingAPI.Models.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SampleFE.Models;
using SampleFE.Services;
using System.ComponentModel.DataAnnotations;

namespace SampleFE.Pages.Admin
{
    //public class EditServiceModel : PageModel
    //{
    //    private readonly ApiClientService _apiClient;
    //    public EditServiceModel(ApiClientService apiClient) => _apiClient = apiClient;

    //    [BindProperty]
    //    public UpdateServiceDto Input { get; set; }

    //    [BindProperty(SupportsGet = true)]
    //    public Guid Id { get; set; }

    //public async Task<IActionResult> OnGetAsync()
    //{
    //    var service = await _apiClient.GetServiceByIdAsync(Id);
    //    if (service == null) return NotFound();

    //    Input = new UpdateServiceDto
    //    {
    //        Id = service.Id,
    //        Name = service.Name,
    //        Description = service.Description,
    //        Price = service.Price
    //    };
    //    return Page();
    //}

    //public async Task<IActionResult> OnPostAsync()
    //{
    //    if (!ModelState.IsValid) return Page();

    //    Input.Id = Id;
    //    var response = await _apiClient.UpdateServiceAsync(Input);
    //    if (response.IsSuccessStatusCode)
    //    {
    //        return RedirectToPage("/Admin/Services");
    //    }

    //    ModelState.AddModelError(string.Empty, "Error updating service.");
    //    return Page();
    //}
    //}
    public class EditServiceModel : PageModel
    {
        private readonly ApiClientService _apiClient;

        public EditServiceModel(ApiClientService apiClient)
        {
            _apiClient = apiClient;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public class InputModel
        {
            public Guid Id { get; set; }
            [Required, StringLength(100)]
            public string Name { get; set; }
            [Required, StringLength(500)]
            public string Description { get; set; }
            [Required, DataType(DataType.Currency), Range(0, 10000)]
            public decimal Price { get; set; }
            [Display(Name = "Is this service currently available?")]
            public bool IsAvailable { get; set; }
        }

        public async Task<IActionResult> OnGetAsync(Guid id)
        {
            var services = await _apiClient.GetAllServicesODataAsync($"$filter=id eq {id}");
            var service = services.FirstOrDefault();
            if (service == null)
            {
                return NotFound();
            }

            Input = new InputModel
            {
                Id = service.Id,
                Name = service.Name,
                Description = service.Description,
                Price = service.Price,
                IsAvailable = service.IsAvailable
            };

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var serviceToUpdate = new UpdateServiceDto
            {
                Id = Input.Id,
                Name = Input.Name,
                Description = Input.Description,
                Price = Input.Price,
                IsAvailable = Input.IsAvailable
            };

            await _apiClient.UpdateServiceAsync(serviceToUpdate);

            return RedirectToPage("/Admin/Services");
        }
    }
}
