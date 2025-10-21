using System;
using System.Windows;
using WPF_SERVER.Data;
using WPF_SERVER.Network;
using WPF_SERVER.Services;

namespace WPF_SERVER
{
    public partial class MainWindow : Window
    {
        private readonly BookService_HoangSon _bookService;
        private readonly TcpServer _server;

        public MainWindow()
        {
            InitializeComponent();

            var factory = new LibraryContextFactory();
            var context = factory.CreateDbContext(null);

            var dbInitializer = new DatabaseInitializer(context);
            AddLog(dbInitializer.Initialize());

            _bookService = new BookService_HoangSon(context);
            _server = new TcpServer(2025, AddLog, _bookService.ProcessRequest);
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
