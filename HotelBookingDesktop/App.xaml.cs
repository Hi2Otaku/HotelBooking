using HotelBookingAPI.Configurations;
using HotelBookingDesktop.Extensions;
using HotelBookingDesktop.Interfaces;
using HotelBookingDesktop.Services;
using HotelBookingDesktop.Views;
using HotelBookingDesktop.Views.PartialViews;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http;
using System.Windows;

namespace HotelBookingDesktop
{
    public partial class App : System.Windows.Application
    {
        public new static App Current => (System.Windows.Application.Current as App);
        public static IServiceProvider Services { get; private set; } = null!;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var services = new ServiceCollection();
            ConfigureServices(services);

            Services = services.BuildServiceProvider();

            var loginWindow = Services.GetRequiredService<LoginWindow>();
            loginWindow.Show();
        }

        private void ConfigureServices(IServiceCollection services)
        {
            // Token storage
            services.AddSingleton<ITokenStorage, TokenStorage>();
            services.AddAutoMapper(typeof(App).Assembly);
            services.Configure<AuthTokenOptions>(opt =>
            {
                opt.Name = "AccessToken";
                opt.Expires = 1; // hour
                opt.HttpOnly = true;
                opt.Secure = true;
            });

            services.AddHttpClient("api", client =>
            {
                client.BaseAddress = new Uri("https://localhost:7019/api/");
            })
            .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
            {
                UseCookies = false,
                ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true
            });

            services.AddTransient<LoginWindow>();
            services.AddTransient<MainWindow>();
            services.AddTransient<StaffWindow>();            
			services.AddTransient<AddEditBookingWindow>();
            services.AddScoped<BookingPage>();
			services.AddScoped<RoomPage>();
            services.AddScoped<CustomerPage>();
            services.AddScoped<ServicePage>();
            services.AddScoped<ServiceService>();
            services.AddScoped<OrderService>();
            services.AddScoped<RoomTypeService>();
            services.AddSingleton<SignalRService>();
            services.AddScoped<IApiService, ApiService>();
            services.AddScoped<RoomService>();
            services.AddScoped<UserService>();
            services.AddScoped<ImageService>();
            services.AddScoped<BookingService>();
        }
    }

}