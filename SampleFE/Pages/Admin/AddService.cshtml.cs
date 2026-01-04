
using HotelBookingAPI.Models.DTO;
using HotelBookingAPI.Models.DTO.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SampleFE.Models;
using SampleFE.Services;
using System.ComponentModel.DataAnnotations;

namespace SampleFE.Pages.Admin
{

    //public class AddServiceModel : PageModel
    //{
    //    private readonly ApiClientService _apiClient;
    //    public AddServiceModel(ApiClientService apiClient) => _apiClient = apiClient;

    //    [BindProperty]
    //    public CreateServiceDto Input { get; set; }

    //    public void OnGet() { }

    //    public async Task<IActionResult> OnPostAsync()
    //    {
    //        if (!ModelState.IsValid) return Page();

    //        var response = await _apiClient.CreateServiceAsync(Input);

    //        if (response.IsSuccessStatusCode)
    //        {
    //            return RedirectToPage("/Admin/Services");
    //        }

    //        ModelState.AddModelError(string.Empty, "Error creating service.");
    //        return Page();
    //    }
    //}

    public class AddServiceModel : PageModel
    {
        private readonly ApiClientService _apiClient;

        public AddServiceModel(ApiClientService apiClient)
        {
            _apiClient = apiClient;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public class InputModel
        {
            [Required, StringLength(100)]
            public string Name { get; set; }

            [Required, StringLength(500)]
            public string Description { get; set; }

            [Required, DataType(DataType.Currency)]
            [Range(0, 10000, ErrorMessage = "Price must be between 0 and 10,000.")]
            public decimal Price { get; set; }

            [Display(Name = "Is this service currently available?")]
            public bool IsAvailable { get; set; }
        }

        public void OnGet()
        {
            // Nothing to do on GET for this page
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var newService = new CreateServiceDto
            {
                Name = Input.Name,
                Description = Input.Description,
                Price = Input.Price,
                IsAvailable = Input.IsAvailable
            };

            _apiClient.CreateServiceAsync(newService);

            return RedirectToPage("/Admin/Services");
        }
    }
}
