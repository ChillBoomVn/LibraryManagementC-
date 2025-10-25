using System;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;

namespace WPF_SERVER.Network
{
    public class TcpServer
    {
        private readonly int _port;
        private TcpListener _server;
        private readonly Action<string> _logger;
        private readonly Func<string, string> _requestProcessor;

        public TcpServer(int port, Action<string> logger, Func<string, string> requestProcessor)
        {
            _port = port;
            _logger = logger;
            _requestProcessor = requestProcessor;
        }

        public void Start()
        {
            Task.Run(() => RunServer());
        }

        private void RunServer()
        {
            try
            {
                _server = new TcpListener(IPAddress.Parse("127.0.0.1"), _port);
                _server.Start();
                _logger($"🖥️ Server listening on 127.0.0.1:{_port}");

                while (true)
                {
                    var client = _server.AcceptTcpClient();
                    _logger("🔗 Client connected");

                    // ✅ Giao cho ClientHandler xử lý
                    var handler = new ClientHandler(client, _logger, _requestProcessor);
                    Task.Run(() => handler.Handle());
                }
            }
            catch (Exception ex)
            {
                _logger($"❌ Server error: {ex.Message}");
            }
        }
    }
}
