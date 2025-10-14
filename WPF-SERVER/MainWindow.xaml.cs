using Microsoft.EntityFrameworkCore;
using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Windows;
using WPF_SERVER.Data;
using WPF_SERVER.Models;
using System.Text.Json.Serialization;

namespace WPF_SERVER
{
    public partial class MainWindow : Window
    {
        private readonly LibraryContext _context;
        private TcpListener _server;
        private readonly int _port = 2025;

        public MainWindow()
        {
            InitializeComponent();

            // Create DbContext using the factory
            var factory = new LibraryContextFactory();
            _context = factory.CreateDbContext(null);

            // Use DatabaseInitializer to check or create the database
            var dbInitializer = new DatabaseInitializer(_context);
            string dbMessage = dbInitializer.Initialize();
            AddLog(dbMessage);

            AddLog("🚀 Starting TCP server...");
            Task.Run(() => StartServer());
        }

        private void StartServer()
        {
            try
            {
                _server = new TcpListener(IPAddress.Parse("127.0.0.1"), _port);
                _server.Start();
                AddLog($"🖥️ TCP Server is listening on 127.0.0.1:{_port}");

                while (true)
                {
                    var client = _server.AcceptTcpClient();
                    AddLog("🔗 A client has connected!");
                    Task.Run(() => HandleClient(client));
                }
            }
            catch (Exception ex)
            {
                AddLog($"❌ Server error: {ex.Message}");
            }
        }

        private void HandleClient(TcpClient client)
        {
            try
            {
                NetworkStream stream = client.GetStream();
                byte[] buffer = new byte[2048];
                int bytesRead = stream.Read(buffer, 0, buffer.Length);
                string request = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                AddLog($"📩 Received request: {request}");

                string response = ProcessRequest(request);
                byte[] data = Encoding.UTF8.GetBytes(response);
                stream.Write(data, 0, data.Length);

                AddLog($"📤 Sent response ({response.Length} bytes)");
                client.Close();
            }
            catch (Exception ex)
            {
                AddLog($"⚠️ Error handling client: {ex.Message}");
            }
        }

        private string ProcessRequest(string request)
        {
            var options = new JsonSerializerOptions
            {
                ReferenceHandler = ReferenceHandler.IgnoreCycles, // ✅ Bỏ vòng lặp giữa Book ↔ Category
                WriteIndented = false,
                PropertyNameCaseInsensitive = true
            };

            try
            {
                if (request.StartsWith("GET_ALL_BOOKS", StringComparison.OrdinalIgnoreCase))
                {
                    var books = _context.Books.Include(b => b.Category).ToList();
                    return JsonSerializer.Serialize(books, options); // ✅ Thêm options vào đây
                }
                else if (request.StartsWith("GET_BOOK:", StringComparison.OrdinalIgnoreCase))
                {
                    int id = int.Parse(request.Split(':')[1]);
                    var book = _context.Books.Include(b => b.Category).FirstOrDefault(b => b.BookID == id);
                    return book == null ? "NOT_FOUND" : JsonSerializer.Serialize(book, options); // ✅ Thêm options
                }
                else if (request.StartsWith("ADD_BOOK:", StringComparison.OrdinalIgnoreCase))
                {
                    string json = request.Substring("ADD_BOOK:".Length);
                    var book = JsonSerializer.Deserialize<Book>(json);
                    _context.Books.Add(book);
                    _context.SaveChanges();
                    return "OK";
                }
                else if (request.StartsWith("UPDATE_BOOK:", StringComparison.OrdinalIgnoreCase))
                {
                    string json = request.Substring("UPDATE_BOOK:".Length);
                    var book = JsonSerializer.Deserialize<Book>(json);
                    _context.Books.Update(book);
                    _context.SaveChanges();
                    return "OK";
                }
                else if (request.StartsWith("DELETE_BOOK:", StringComparison.OrdinalIgnoreCase))
                {
                    int id = int.Parse(request.Split(':')[1]);
                    var book = _context.Books.FirstOrDefault(b => b.BookID == id);
                    if (book == null) return "NOT_FOUND";
                    _context.Books.Remove(book);
                    _context.SaveChanges();
                    return "OK";
                }
                else if (request.StartsWith("PING", StringComparison.OrdinalIgnoreCase))
                {
                    return "PONG";
                }

                return "UNKNOWN_COMMAND";
            }
            catch (Exception ex)
            {
                return $"ERROR: {ex.Message}";
            }
        }




        private void AddLog(string message)
        {
            Dispatcher.Invoke(() =>
            {
                LogList.Items.Add($"[{DateTime.Now:HH:mm:ss}] {message}");
                LogList.ScrollIntoView(LogList.Items[^1]);
            });
        }
    }
}
