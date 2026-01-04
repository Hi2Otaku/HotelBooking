using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using System.ComponentModel.DataAnnotations;
using SampleFE.Models;
using SampleFE.Services;
using SampleFE.Models.DTOs;
using System.Text.Json;
using HotelBookingAPI.Models.Entities;


namespace SampleFE.Pages.Auth
{
    public class LoginModel : PageModel
    {
        private readonly ApiClientService _apiClient;
        public LoginModel(ApiClientService apiClient) => _apiClient = apiClient;

        [BindProperty]
        public LoginDto Input { get; set; }
        public IActionResult OnGet()
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToPage("/Index");
            }
            return Page();
        }
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            var response = await _apiClient.LoginAsync(Input);

            if (response.IsSuccessStatusCode)
            {
                string token = null;

                // Read the response content to get the JWT token
                if (response.Headers.TryGetValues("Set-Cookie", out var headerValues))
                {
                    // The header value is typically "Bearer {token}"
                    var bearerToken = headerValues.FirstOrDefault(h => h.StartsWith("HotelBookingAuthToken=", StringComparison.OrdinalIgnoreCase));
                    if (bearerToken != null)
                    {
                        var valuePart = bearerToken.Substring("HotelBookingAuthToken=".Length);
                        // 2. Find the first semicolon, which marks the end of the token value.
                        int semicolonIndex = valuePart.IndexOf(';');

                        if (semicolonIndex > -1)
                        {
                            // Get the substring from the start to the semicolon.
                            token = valuePart.Substring(0, semicolonIndex);
                        }
                        else
                        {
                            // If there's no semicolon, the whole value is the token.
                            token = valuePart;
                        }                        
                    }
                }
                
                if (token == null)
                {
                    ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                    return Page();
                }

                // Set the authentication cookie with the JWT token                
                Response.Cookies.Append("AuthToken", token, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true, // Use Secure if your site is HTTPS
                    SameSite = SameSiteMode.Strict,
                    Expires = DateTimeOffset.UtcNow.AddHours(1) // Set an appropriate expiration time
                });

                // Decode the JWT to get the user's role (this is a simplified example)
                var handler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
                var jwtToken = handler.ReadJwtToken(token);                
                var role = jwtToken.Claims.FirstOrDefault(c => c.Type == "role")?.Value;
                if (string.IsNullOrEmpty(role))
                {
                    ModelState.AddModelError(string.Empty, "User role not found in token.");
                    return Page();
                }
                var userId = jwtToken.Claims.FirstOrDefault(c => c.Type == "sub")?.Value;
                var userEmail = jwtToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
                var userName = jwtToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value;

                var claims = new List<Claim>
                {
                    new Claim("userId", userId),
                    new Claim(ClaimTypes.Role, role) // This claim is essential for the policies to work
                };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

                // Redirect based on the role
                if (role == "Admin")
                {
                    return RedirectToPage("/Admin/Index");
                }
                return RedirectToPage("/Profile/Index");
            }

            ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            return Page();
        }
        private class LoginResponse
        {
            public string Token { get; set; }
        }
    }

    

    //public class LoginModel : PageModel
    //{
    //    private readonly ApiClientService _apiClient;
    //    public LoginModel(ApiClientService apiClient) => _apiClient = apiClient;

    //    [BindProperty]
    //    public LoginDto Input { get; set; }

    //    public async Task<IActionResult> OnPostAsync()
    //    {
    //        if (!ModelState.IsValid) return Page();            

    //        var response = await _apiClient.LoginAsync(Input);            

    //        if (response.IsSuccessStatusCode)
    //        {                
    //            // The API's response includes the Set-Cookie header with the JWT token.
    //            // We need to read that header and apply it to our own response to the browser.
    //            if (response.Headers.TryGetValues("Set-Cookie", out var setCookieHeaders))
    //            {
    //                foreach (var header in setCookieHeaders)
    //                {                        
    //                    // This passes the cookie from the API response to the user's browser
    //                    Response.Headers.Append("Set-Cookie", header);
    //                }
    //                return RedirectToPage("/Index");
    //            } else
    //            {
    //                ModelState.AddModelError(string.Empty, "Invalid username or password.");
    //                return Page();
    //            }
    //            // In a real app, you would decode the JWT to get the user's role for a precise redirect.
    //            // For now, we redirect to the home page and let the layout handle the rest.                
    //        } else
    //        {
    //            ModelState.AddModelError(string.Empty, "Invalid username or password.");
    //            return Page();
    //        }            
    //    }
    //}

}
