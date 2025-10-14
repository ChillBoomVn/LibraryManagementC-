using System;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace ProjectPRN222.Helpers
{
    public static class TcpClientHelper
    {
        private const string ServerIp = "127.0.0.1";
        private const int ServerPort = 2025;

        public static async Task<string> SendRequestAsync(string message)
        {
            try
            {
                using (TcpClient client = new TcpClient())
                {
                    await client.ConnectAsync(ServerIp, ServerPort);
                    NetworkStream stream = client.GetStream();

                    byte[] dataToSend = Encoding.UTF8.GetBytes(message);
                    await stream.WriteAsync(dataToSend, 0, dataToSend.Length);

                    byte[] buffer = new byte[16384];
                    int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                    string response = Encoding.UTF8.GetString(buffer, 0, bytesRead);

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
