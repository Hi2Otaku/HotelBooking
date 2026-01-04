using HotelBookingAPI.Configurations;
using HotelBookingAPI.Interfaces;
using HotelBookingAPI.Mappings;
using HotelBookingAPI.Models.Entities;
using HotelBookingAPI.Models.Roles;
using HotelBookingAPI.Persistence;
using HotelBookingAPI.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Text.Json.Serialization;
using Application.Services;
using HotelBookingAPI.Extensions;
using VNPAY.NET;
using Microsoft.AspNetCore.OData;
using Microsoft.OData.Edm;
using Microsoft.OData.ModelBuilder;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .AddOData(options => options
        .AddRouteComponents("odata", GetEdmModel())
        .AddRouteComponents("api", GetEdmModel())
        .EnableQueryFeatures(null)
        .Select()
        .Filter()
        .OrderBy()
        .Expand()
        .Count()
        .SetMaxTop(1000)
        .SkipToken())
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    });
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddAutoMapper(typeof(MappingProfile));

#region Dependency Injections

builder.Services.AddDbContext<ApplicationDbContext>();
builder.Services.AddScoped<ApplicationDbContext>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

builder.Services.AddScoped<BookingService>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<HotelBookingAPI.Services.RoomService>();
builder.Services.AddScoped<ReviewService>();
builder.Services.AddScoped<RoomTypeService>();
builder.Services.AddScoped<ServiceService>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<ServiceService>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<ImageService>();
builder.Services.AddScoped<ServiceBookingService>();

#endregion

builder.Services.AddScoped<JwtHelper>();

// EF Identity configurations
builder.Services.AddScoped<UserManager<User>>();
builder.Services.AddScoped<RoleManager<IdentityRole<Guid>>>();
builder.Services.Configure<IdentityOptions>(options =>
{
    // Password settings
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequireUppercase = true;
    options.Password.RequiredLength = 6;
    options.Password.RequiredUniqueChars = 1;

    // Lockout settings
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;

    // User settings
    options.User.AllowedUserNameCharacters =
    "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
    options.User.RequireUniqueEmail = true;
});

builder.Services.AddIdentity<User, IdentityRole<Guid>>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();


builder.Services.AddSignalR();
builder.Services.AddAuthentication();
builder.Services.AddAuthorization();


builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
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
    });

// Add the authorization middleware with hierarchy-based auth policies
builder.Services.AddAuthorizationBuilder()
    .AddPolicy("CustomerPolicy", policy => policy.RequireRole(UserRoles.Customer, UserRoles.Admin))
    .AddPolicy("AdminPolicy", policy => policy.RequireRole(UserRoles.Admin))
    .AddPolicy("StaffPolicy", policy => policy.RequireRole(UserRoles.Staff));


// Auth token configuration
builder.Services.Configure<AuthTokenOptions>(
    builder.Configuration.GetSection("AuthTokenOptions")
);


// Cookie configuration + CORS
builder.Services.Configure<CookiePolicyOptions>(options =>
{
    // This lambda determines whether user consent for non-essential cookies is needed for a given request.
    options.CheckConsentNeeded = context => true;
    options.MinimumSameSitePolicy = SameSiteMode.None;
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        builder => builder
            .SetIsOriginAllowed(origin => new Uri(origin).Host == "localhost") // Allow any localhost port
            .AllowCredentials()
            .AllowAnyHeader()
            .AllowAnyMethod());
});

builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenLocalhost(7019, listenOptions =>
    {
        listenOptions.UseHttps();
    });
});

var app = builder.Build();
static IEdmModel GetEdmModel()
{
    var builder = new ODataConventionModelBuilder();

    builder.EntitySet<Room>("Rooms");
    builder.EntitySet<RoomType>("RoomTypes");
    builder.EntitySet<Review>("Reviews");

    var roomEntity = builder.EntityType<Room>();
    roomEntity.HasKey(r => r.Id);

    roomEntity.HasRequired(r => r.RoomType, (r, rt) => r.RoomTypeId == rt.Id);

    var roomTypeEntity = builder.EntityType<RoomType>();
    roomTypeEntity.HasKey(rt => rt.Id);


    var reviewEntity = builder.EntityType<Review>();
    reviewEntity.HasKey(r => r.Id);

    if (typeof(Review).GetProperty("Room") != null)
    {
        reviewEntity.HasRequired(r => r.Room, (r, room) => r.RoomId == room.Id);
    }

    return builder.GetEdmModel();
}

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    // Update database to use the lastest migrations, ignored if database is up to date
    var db = services.GetRequiredService<ApplicationDbContext>();

    var pendingMigrations = db.Database.GetPendingMigrations().ToList();
    if (pendingMigrations.Count != 0)
    {
        db.Database.Migrate();
    }

    var roleManager = services.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
    if (!await roleManager.RoleExistsAsync(UserRoles.Admin))
    {
        await roleManager.CreateAsync(new IdentityRole<Guid>(UserRoles.Admin));
    }

    if (!await roleManager.RoleExistsAsync(UserRoles.Customer))
    {
        await roleManager.CreateAsync(new IdentityRole<Guid>(UserRoles.Customer));
    }

    if (!await roleManager.RoleExistsAsync(UserRoles.Staff))
    {
        await roleManager.CreateAsync(new IdentityRole<Guid>(UserRoles.Staff));
    }
    var userManager = services.GetRequiredService<UserManager<User>>();

    var passwordValidators = userManager.PasswordValidators;
    var userValidators = userManager.UserValidators;
    userManager.PasswordValidators.Clear();
    userManager.UserValidators.Clear();

    var admin = await userManager.FindByNameAsync("admin");
    if (admin == null)
    {
        admin = new User
        {
            Id = Guid.NewGuid(),
            UserName = "admin",
            Email = "admin@hotelbooking.com",
        };

        await userManager.CreateAsync(admin, "admin");
        await userManager.AddToRoleAsync(admin, UserRoles.Admin);
    }

    var customer = await userManager.FindByNameAsync("customer");
    if (customer == null)
    {
        customer = new User
        {
            Id = Guid.NewGuid(),
            UserName = "customer",
            Email = "customer@hotelbooking.com",
        };

        await userManager.CreateAsync(customer, "customer");
        await userManager.AddToRoleAsync(customer, UserRoles.Customer);
    }

    var staff = await userManager.FindByNameAsync("staff");
    if (staff == null)
    {
        staff = new User
        {
            Id = Guid.NewGuid(),
            UserName = "staff",
            Email = "staff@hotelbooking.com",
        };

        await userManager.CreateAsync(staff, "staff");
        await userManager.AddToRoleAsync(staff, UserRoles.Staff);
    }

    foreach (var validator in passwordValidators)
    {
        userManager.PasswordValidators.Add(validator);
    }

    foreach (var validator in userValidators)
    {
        userManager.UserValidators.Add(validator);
    }

    if (db.ChangeTracker.HasChanges())
    {
        await db.SaveChangesAsync();
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapHub<ServiceOrderHub>("/serviceOrderHub");

app.UseCors("AllowFrontend");

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
