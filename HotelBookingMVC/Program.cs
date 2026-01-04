using Application.Services;
using HotelBookingAPI.Configurations;
using HotelBookingAPI.Models.Roles;
using HotelBookingMVC.Interfaces.Api;
using HotelBookingMVC.Services;
using HotelBookingMVC.Services.Api;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<IApiService, ApiService>();
builder.Services.AddScoped<ServiceService>();
builder.Services.AddScoped<RoomHttpService>();
builder.Services.AddScoped<ReviewService>();
builder.Services.AddScoped<HotelBookingMVC.Services.RoomTypeService>();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
           .AddJwtBearer(options =>
           {
               options.TokenValidationParameters = new TokenValidationParameters
               {
                   ValidateIssuer = true,
                   ValidateAudience = true,
                   ValidateLifetime = true,
                   ValidateIssuerSigningKey = true,
                   ValidIssuer = builder.Configuration["Jwt:Issuer"],
                   ValidAudience = builder.Configuration["Jwt:Audience"],
                   IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Secret"]))
               };

               options.Events = new JwtBearerEvents
               {
                   OnMessageReceived = context =>
                   {
                       if (context.Request.Cookies.TryGetValue(builder.Configuration["AuthTokenOptions:Name"], out var token))
                       {
                           context.Token = token;
                       }

                       return Task.CompletedTask;
                   }
               };
           })
           .AddCookie(options =>
           {
               options.LoginPath = "/Authentication/Login"; // Where to redirect when not logged in
               options.AccessDeniedPath = "/Authentication/AccessDenied"; // For unauthorized access
           });
builder.Services.AddAuthorizationBuilder()
               .AddPolicy("MemberPolicy", policy => policy.RequireRole(UserRoles.Admin, UserRoles.Customer))
               .AddPolicy("Admin", policy => policy.RequireRole(UserRoles.Admin));

//HttpClient
builder.Services.AddHttpClient("api", httpClient =>
{
    httpClient.BaseAddress = new Uri("https://localhost:7019/api/");
});

builder.Services.Configure<AuthTokenOptions>(
    builder.Configuration.GetSection("AuthTokenOptions")
);

builder.Services.AddHttpContextAccessor();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}


app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();