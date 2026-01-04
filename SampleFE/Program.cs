
using HotelBookingAPI.Configurations;
using HotelBookingAPI.Models.Roles;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using SampleFE.Models;
using SampleFE.Services;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages()
    .AddRazorPagesOptions(options =>
    {
        options.Conventions.AuthorizeFolder("/Admin", "AdminOnly");
        options.Conventions.AuthorizeFolder("/Profile", "CustomerOnly");
    });

// --- THE CHANGE IS HERE ---
// Register IHttpContextAccessor to allow services to access the current request's context (and cookies)
builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

// Register HttpClient and configure it to be used by our ApiClientService
builder.Services.AddHttpClient<ApiClientService>(client =>
{
    // Configure the base address of your backend API from appsettings.json
    string apiBaseUrl = builder.Configuration["ApiBaseUrl"];
    if (string.IsNullOrEmpty(apiBaseUrl))
    {
        throw new InvalidOperationException("ApiBaseUrl is not configured in appsettings.json");
    }
    client.BaseAddress = new Uri(apiBaseUrl);
});

// Authorization services and policies remain the same
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
    options.AddPolicy("CustomerOnly", policy => policy.RequireRole("Customer"));
});

// Cookie authentication remains the same. The API will be responsible for creating
// the cookie, and this front-end will be responsible for receiving and sending it.
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Login";
        options.AccessDeniedPath = "/Auth/AccessDenied";
    });

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();

app.Run();