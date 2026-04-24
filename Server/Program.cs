using Server.Network;
using Server.Services;
using Server.Data;

namespace Server
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Nhap port: ");
            string? input = Console.ReadLine();

            if (!int.TryParse(input, out int port) || port < 1 || port > 65535)
            {
                Console.WriteLine("Port khong hop le, dung port mac dinh 9000.");
                port = 9000;
            }

            var store = new DataStore();
            var mgr = new BookingManager(store);
            var server = new SocketServer(port, mgr);
            server.Start();
            Console.ReadLine();
        }
    }
}