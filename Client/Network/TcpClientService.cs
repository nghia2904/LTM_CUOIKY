using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Shared.Protocol;

namespace Client.Networking;

public class TcpClientService
{
    private TcpClient client;
    private NetworkStream stream;

    public async Task Connect(string ip, int port)
    {
        client = new TcpClient();
        await client.ConnectAsync(ip, port);
        stream = client.GetStream();
    }

    public async Task Send(Shared.Protocol.Message msg)
    {
        if (stream == null || !client.Connected)
            throw new InvalidOperationException("Chưa kết nối tới server.");

        try
        {
            var json = JsonSerializer.Serialize(msg) + "\n";
            var data = Encoding.UTF8.GetBytes(json);
            await stream.WriteAsync(data, 0, data.Length);
        }
        catch (IOException ex)
        {
            Console.WriteLine($"[Send Error] Mất kết nối: {ex.Message}");
            throw;
        }
    }

    public async Task<Shared.Protocol.Message> Receive()
    {
        byte[] buffer = new byte[4096];
        int bytes = await stream.ReadAsync(buffer, 0, buffer.Length);

        if (bytes == 0) return null;

        var json = Encoding.UTF8.GetString(buffer, 0, bytes).Trim();
        return JsonSerializer.Deserialize<Shared.Protocol.Message>(json);
    }
}