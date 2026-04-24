using Message = Shared.Protocol.Message;
using Client.Networking;
using Client.Networking;
using Shared.Protocol;
using System.Text.Json;
using System.Threading.Tasks;

namespace Client.Services
{
    public class ApiService
    {
        private readonly TcpClientService tcp;

        public ApiService(TcpClientService tcp)
        {
            this.tcp = tcp;
        }

        public async Task<Message> Login(string phone, string name)
        {
            var payload = JsonSerializer.Serialize(new
            {
                Phone = phone,
                Name = name
            });

            await tcp.Send(new Message(MessageType.Login, payload));
            return await tcp.Receive();
        }

        public async Task<Message> GetRooms()
        {
            await tcp.Send(new Message(MessageType.GetRooms));
            return await tcp.Receive();
        }

        public async Task<Message> GetSlots(string roomId, string date)
        {
            var payload = JsonSerializer.Serialize(new
            {
                RoomId = roomId,
                Date = date
            });

            await tcp.Send(new Message(MessageType.GetSlots, payload));
            return await tcp.Receive();
        }

        public async Task<Message> Book(string roomId, string slotId, string date)
        {
            var payload = JsonSerializer.Serialize(new
            {
                RoomId = roomId,
                SlotId = slotId,
                Date = date
            });

            await tcp.Send(new Message(MessageType.Book, payload));
            return await tcp.Receive();
        }

        public async Task<Message> Cancel(string bookingId)
        {
            var payload = JsonSerializer.Serialize(new
            {
                BookingId = bookingId
            });

            await tcp.Send(new Message(MessageType.Cancel, payload));
            return await tcp.Receive();
        }

        public async Task<Message> MyBookings()
        {
            await tcp.Send(new Message(MessageType.GetMyBookings));
            return await tcp.Receive();
        }
    }
}