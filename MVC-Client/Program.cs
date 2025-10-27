using MVC_Client.Services; // ✅ Import TcpClientService
using System.Threading.Tasks;

var builder = WebApplication.CreateBuilder(args);

// ================================
// ✅ 1️⃣ Thêm cache & session service
builder.Services.AddDistributedMemoryCache(); // cần thiết cho session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // thời gian sống của session
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// ✅ 2️⃣ Thêm HttpContextAccessor (nếu dùng session trong service)
builder.Services.AddHttpContextAccessor();

// ================================
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<TcpClientService>();

var app = builder.Build();

// ✅ Khi app khởi động, test kết nối TCP tới WPF-SERVER
Task.Run(async () =>
{
    var tcpService = new TcpClientService();
    string response = await tcpService.SendRequestAsync("PING");
    Console.WriteLine($"[Client] Kết quả kiểm tra kết nối server: {response}");
});

// ================================
// ✅ 3️⃣ Cấu hình middleware pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// ✅ Bắt buộc: bật session TRƯỚC khi tới UseAuthorization
app.UseSession();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
<<<<<<< HEAD
    pattern: "{controller=Home}/{action=Index}/{id?}")
=======
    pattern: "{controller=Accountant}/{action=Index}/{id?}")
>>>>>>> 04a192a9da84c0a101cbca7c09f16aa4f16e9526
    .WithStaticAssets();

app.Run();
