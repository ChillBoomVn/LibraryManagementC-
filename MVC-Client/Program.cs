using MVC_Client.Services; // ✅ Import TcpClientService
using System.Threading.Tasks;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddSingleton<MVC_Client.Services.TcpClientService>();

var app = builder.Build();

// ✅ Khi app khởi động, test kết nối TCP tới WPF-SERVER
Task.Run(async () =>
{
    var tcpService = new TcpClientService();
    string response = await tcpService.SendRequestAsync("PING");
    Console.WriteLine($"[Client] Kết quả kiểm tra kết nối server: {response}");
});

// Cấu hình pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
