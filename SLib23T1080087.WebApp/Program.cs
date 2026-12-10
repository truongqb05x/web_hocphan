using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using SLib23T1080087.BusinessLayer;
using SLib23T1080087.DataLayer.Interfaces;
using SLib23T1080087.DataLayer.SQLServer;
using SLib23T1080087.Models.Entities;
using System.Globalization;


var builder = WebApplication.CreateBuilder(args);

// Đăng ký MVC
builder.Services.AddControllersWithViews();

// Đăng ký DbHelper
builder.Services.AddScoped<DbHelper>();

// Đăng ký Responsitory thông qua interface
builder.Services.AddScoped<IAuthorResponsitory, AuthorResponsitory>();

builder.Services.AddScoped<IPublisherResponsitory, PublisherResponsitory>();


builder.Services.AddScoped<ILanguageResponsitory, LanguageResponsitory>();


builder.Services.AddScoped<ICategoryResponsitory, CategoryResponsitory>();


builder.Services.AddScoped<ILocationResponsitory, LocationResponsitory>();


builder.Services.AddScoped<IMemberTypeResponsitory, MemberTypeResponsitory>();
builder.Services.AddScoped<IBookResponsitory, BookResponsitory>();
//Book va BookCopy
builder.Services.AddScoped<IBookCopyResponsitory, BookCopyResponsitory>();
builder.Services.AddScoped<ILoanResponsitory, LoanResponsitory>();


// Member
builder.Services.AddScoped<IMemberResponsitory, MemberResponsitory>();

builder.Services.AddScoped<IEmployeeResponsitory, EmployeeResponsitory>();
builder.Services.AddScoped<IPasswordHasher<Employee>, PasswordHasher<Employee>>();

// Đăng ký Service
builder.Services.AddScoped<MemberService>();
builder.Services.AddScoped<AuthorService>();
builder.Services.AddScoped<PublisherService>();
builder.Services.AddScoped<LanguageService>();
builder.Services.AddScoped<CategoryService>();
builder.Services.AddScoped<LocationService>();
builder.Services.AddScoped<MemberTypeService>();

builder.Services.AddScoped<BookService>();
builder.Services.AddScoped<BookCopyService>();
builder.Services.AddScoped<LoanService>();
builder.Services.AddScoped<EmployeeService>();
builder.Services.AddScoped<AccountService>();



// Add services to the container.
builder.Services.AddControllersWithViews();

// Cấu hình định dạng Việt Nam
var vietnameseCulture = new CultureInfo("vi-VN");

var localizationOptions = new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(vietnameseCulture),
    SupportedCultures = new List<CultureInfo>
    {
        vietnameseCulture
    },
    SupportedUICultures = new List<CultureInfo>
    {
        vietnameseCulture
    }
};

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";

        options.Cookie.Name = "SLib23T1080087.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.IsEssential = true;

        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// Áp dụng cấu hình Culture
app.UseRequestLocalization(localizationOptions);

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
