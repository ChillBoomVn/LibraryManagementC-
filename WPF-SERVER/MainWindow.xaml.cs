using Microsoft.EntityFrameworkCore;
using System;
using System.Windows;
using WPF_SERVER.Data;
using WPF_SERVER.Network;
using WPF_SERVER.Services;

namespace WPF_SERVER
{
    public partial class MainWindow : Window
    {
        private readonly ServiceManager _serviceManager;
        private readonly TcpServer _server;
        private readonly LibraryContext _context;          // ✅ thêm dòng này
        private readonly BookService_HoangSon _bookService; // ✅ thêm dòng này

        public MainWindow()
        {
            InitializeComponent();

            var factory = new LibraryContextFactory();
            _context = factory.CreateDbContext(null);      // ✅ dùng _context thay vì var context

            _bookService = new BookService_HoangSon(_context, AddLog);  // ✅ dùng AddLog (hoặc LogMessage)

            var dbInitializer = new DatabaseInitializer(_context);
            AddLog(dbInitializer.Initialize());

            _serviceManager = new ServiceManager(_context);
            _server = new TcpServer(2025, AddLog, _serviceManager.ProcessRequest);
            _server.Start();

            AddLog("🚀 Server started successfully.");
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
