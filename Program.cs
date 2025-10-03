using Microsoft.EntityFrameworkCore;
using ProjectPRN222.Data;
using ProjectPRN222; // thêm namespace để gọi DatabaseInitializer

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<LibraryContext>(options =>
    options.UseSqlServer(connectionString)
);

builder.Services.AddControllersWithViews();

var app = builder.Build();

//
// 🔹 Gọi hàm check/tạo database từ class riêng
//
DatabaseInitializer.Initialize(app.Services);

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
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
