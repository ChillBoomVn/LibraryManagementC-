using System;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace MVC_Client.Services
{
    public class TcpClientService
    {
        private readonly string _serverIp = "127.0.0.1";
        private readonly int _port = 2025;

        public async Task<string> SendRequestAsync(string request)
        {
            try
            {
                using (TcpClient client = new TcpClient())
                {
                    await client.ConnectAsync(_serverIp, _port);
                    using (NetworkStream stream = client.GetStream())
                    {
                        // --- Gửi dữ liệu ---
                        byte[] data = Encoding.UTF8.GetBytes(request);
                        await stream.WriteAsync(data, 0, data.Length);
                        await stream.FlushAsync();

                        // --- Nhận dữ liệu ---
                        byte[] buffer = new byte[4096];
                        StringBuilder responseBuilder = new StringBuilder();
                        int bytesRead;

                        while ((bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length)) > 0)
                        {
                            responseBuilder.Append(Encoding.UTF8.GetString(buffer, 0, bytesRead));
                        }

                        return responseBuilder.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                return $"ERROR: {ex.Message}";
            }
        }

    }
}
