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
                    NetworkStream stream = client.GetStream();

                    // Gửi dữ liệu
                    byte[] data = Encoding.UTF8.GetBytes(request);
                    await stream.WriteAsync(data, 0, data.Length);

                    // Nhận dữ liệu trả về (đọc nhiều lần)
                    byte[] buffer = new byte[4096];
                    StringBuilder responseBuilder = new StringBuilder();
                    int bytesRead;

                    do
                    {
                        bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                        responseBuilder.Append(Encoding.UTF8.GetString(buffer, 0, bytesRead));
                    }
                    while (stream.DataAvailable); // tiếp tục đọc cho đến khi hết dữ liệu

                    string response = responseBuilder.ToString();
                    return response;
                }
            }
            catch (Exception ex)
            {
                return $"ERROR: {ex.Message}";
            }
        }

    }
}
