using ABCDMall.Models;
using ABCDMall.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSession();

// Đăng ký các dịch vụ cho Dependency Injection
builder.Services.AddControllersWithViews();

// Lấy chuỗi kết nối từ cấu hình (đảm bảo không bị null)
var connectionStrings = builder.Configuration["ConnectionStrings:DefaultConnection"].ToString();

builder.Services.AddDbContext<DatabaseContext>(option =>
{
    option.UseLazyLoadingProxies().UseSqlServer(connectionStrings);
});
builder.Services.AddScoped<BrandService, BrandServiceImpl>();
builder.Services.AddScoped<BrandTypeService, BrandTypeServiceImpl>();
builder.Services.AddScoped<ProductService, ProductServiceImpl>();
builder.Services.AddScoped<FloorService, FloorServiceImpl>();
//builder.Services.AddScoped<MovieService, MovieServiceImplement>();
builder.Services.AddScoped<MovieService, MovieServiceImplement>();
builder.Services.AddScoped<GenreService, GenreServiceImplement>();
builder.Services.AddScoped<RoomService, RoomServiceImplement>();
builder.Services.AddScoped<ScreeningService, ScreeningServiceImplement>();
builder.Services.AddScoped<AccountService, AccountServiceImplement>();
builder.Services.AddScoped<SeatService, SeatServiceImplement>();
builder.Services.AddScoped<BookedSeatService, BookedSeatServiceImplement>();
builder.Services.AddScoped<BookingService, BookingServiceImplement>();
builder.Services.AddScoped<MailService, MailServiceImplement>();
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = "CustomerScheme";
})
    .AddCookie("AdminScheme", options => {
        options.LoginPath = "/admin/authentication/login";
        options.AccessDeniedPath = "/admin/authentication/denied";
    })
    .AddCookie("CustomerScheme", options =>
    {
        options.LoginPath = "/customer/authentication/login";
        options.AccessDeniedPath = "/customer/authentication/denied";
    });

var app = builder.Build();


// Middleware setup
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.UseSession();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller}/{action}"
);
app.MapControllerRoute(
    name: "default",
    pattern: "{controller}/{action}"
);
app.Run();
