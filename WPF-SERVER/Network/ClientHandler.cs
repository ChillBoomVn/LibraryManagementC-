using System;
using System.Net.Sockets;
using System.Text;

namespace WPF_SERVER.Network
{
    public class ClientHandler
    {
        private readonly TcpClient _client;
        private readonly Action<string> _logger;
        private readonly Func<string, string> _requestProcessor;

        public ClientHandler(TcpClient client, Action<string> logger, Func<string, string> requestProcessor)
        {
            _client = client;
            _logger = logger;
            _requestProcessor = requestProcessor;
        }

        public void Handle()
        {
            try
            {
                using var stream = _client.GetStream();
                byte[] buffer = new byte[2048];
                int bytesRead = stream.Read(buffer, 0, buffer.Length);
                string request = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                _logger($"📩 Request: {request}");
                string response = _requestProcessor(request);

                byte[] data = Encoding.UTF8.GetBytes(response);
                stream.Write(data, 0, data.Length);
                _logger($"📤 Response ({response.Length} bytes)");
            }
            catch (Exception ex)
            {
                _logger($"⚠️ Client error: {ex.Message}");
            }
            finally
            {
                _client.Close();
                _logger("🔌 Client disconnected");
            }
        }
    }
}
