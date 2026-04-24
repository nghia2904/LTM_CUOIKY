using System;
using System.Net;
using System.Net.Sockets;
using Server.Services;

namespace Server.Network
{
    public class SocketServer
    {
        private readonly int port;
        private readonly BookingManager mgr;
        private Socket serverSocket;

        public SocketServer(int port, BookingManager mgr)
        {
            this.port = port;
            this.mgr = mgr;
        }

        public void Start()
        {
            serverSocket = new Socket(AddressFamily.InterNetwork,
                                       SocketType.Stream,
                                       ProtocolType.Tcp);

            serverSocket.Bind(new IPEndPoint(IPAddress.Any, port));
            serverSocket.Listen(10);

            Console.WriteLine($"[Server] Dang cho ket noi tu port {port}...");

            serverSocket.BeginAccept(OnClientAccepted, null);
        }

        private void OnClientAccepted(IAsyncResult ar)
        {
            try
            {
                Socket client = serverSocket.EndAccept(ar);
                Console.WriteLine($"[+] Client ket noi: {client.RemoteEndPoint}");

                var handler = new ClientHandler(client, mgr);
                handler.Start();

                // Tiếp tục chờ client mới
                serverSocket.BeginAccept(OnClientAccepted, null);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[!] Loi ket noi: {ex.Message}");
            }
        }

        public void Stop()
        {
            try { serverSocket.Close(); } catch { }
            Console.WriteLine("[Server] Da dung.");
        }
    }
}