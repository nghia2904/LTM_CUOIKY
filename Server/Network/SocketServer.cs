using System;
using System.Net;
using System.Net.Sockets;
using Server.Services;

namespace Server.Network
{
    public class SocketServer
    {
        private readonly int _port;
        private readonly BookingManager _mgr;
        private Socket _serverSocket;

        public SocketServer(int port, BookingManager mgr)
        {
            _port = port;
            _mgr = mgr;
        }

        public void Start()
        {
            _serverSocket = new Socket(AddressFamily.InterNetwork,
                                       SocketType.Stream,
                                       ProtocolType.Tcp);

            _serverSocket.Bind(new IPEndPoint(IPAddress.Any, _port));
            _serverSocket.Listen(10);

            Console.WriteLine($"[Server] Đang lắng nghe port {_port}...");

            _serverSocket.BeginAccept(OnClientAccepted, null);
        }

        private void OnClientAccepted(IAsyncResult ar)
        {
            try
            {
                Socket client = _serverSocket.EndAccept(ar);
                Console.WriteLine($"[+] Client kết nối: {client.RemoteEndPoint}");

                var handler = new ClientHandler(client, _mgr);
                handler.Start();

                // Tiếp tục chờ client mới
                _serverSocket.BeginAccept(OnClientAccepted, null);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[!] Lỗi accept: {ex.Message}");
            }
        }

        public void Stop()
        {
            try { _serverSocket.Close(); } catch { }
            Console.WriteLine("[Server] Đã dừng.");
        }
    }
}