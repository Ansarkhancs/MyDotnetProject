using BAL.Interfaces;
using BAL.Reps;
using DAL;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
var connectionString = builder.Configuration.GetConnectionString("DataConnectionString");
builder.Services.AddDbContext<MRContext>(x => x.UseSqlServer(connectionString));
builder.Services.AddScoped<IUser, UserRepo>();
builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<IUserRole,UserRoleRepo>();
builder.Services.AddScoped<IProductType, ProductTypeRepo>();
builder.Services.AddScoped<IPasswordHashService, PasswordHashService>();
builder.Services.AddScoped<IProduct, ProductRepo>();
builder.Services.AddScoped<IVendor, VendorRepo>();
builder.Services.AddScoped<IPO,PORepo>();
builder.Services.AddScoped<ICustomer,CustomerRepo>();
builder.Services.AddScoped<ISales,SalesRepo>();
builder.Services.AddScoped<IProductQuantity, ProductQuantityRepo>();
builder.Services.AddScoped<IDailyExpenses, DailyExpenseRepo>();
builder.Services.AddScoped<ICustomerKata, CustomerKataRepo>();
builder.Services.AddScoped<IDeletedRecord,DeletedRecordRepo>();
builder.Services.AddScoped<ISalesReport, SalesReportRepo>();
builder.Services.AddScoped<IPurchaseReport, PurchaseReportRepo>();



builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
	.AddCookie(option =>
	{
		option.ExpireTimeSpan = TimeSpan.FromMinutes(60 * 1);
		option.LoginPath = "/Account/LogIn";
		option.AccessDeniedPath = "/Account/AccessDenied";
	});
builder.Services.AddSession(option =>
{
	option.IdleTimeout = TimeSpan.FromMinutes(5);
	option.Cookie.HttpOnly = true;
	option.Cookie.IsEssential = true;
});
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

app.UseSession();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
