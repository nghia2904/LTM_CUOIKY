using System;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Collections.Generic;
using Shared.Protocol;
using Shared.Models;
using Server.Services;

namespace Server.Network
{
    public class ClientHandler
    {
        private readonly Socket _socket;
        private readonly BookingManager _mgr;
        private readonly byte[] _buffer = new byte[4096];

        private string _phone;
        private string _name;
        private bool _loggedIn;

        public ClientHandler(Socket socket, BookingManager mgr)
        {
            _socket = socket;
            _mgr = mgr;
        }

        public void Start()
        {
            _socket.BeginReceive(_buffer, 0, _buffer.Length,
                SocketFlags.None, OnReceive, null);
        }

        private void OnReceive(IAsyncResult ar)
        {
            try
            {
                int bytes = _socket.EndReceive(ar);
                if (bytes <= 0) { Disconnect(); return; }

                var json = Encoding.UTF8.GetString(_buffer, 0, bytes).Trim();
                var msg = JsonSerializer.Deserialize<Message>(json);
                var resp = Dispatch(msg);
                Send(resp);

                // Tiếp tục lắng nghe
                _socket.BeginReceive(_buffer, 0, _buffer.Length,
                    SocketFlags.None, OnReceive, null);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[!] Lỗi: {ex.Message}");
                Disconnect();
            }
        }

        private Message Dispatch(Message msg)
        {
            var type = Enum.Parse<MessageType>(msg.Type);

            if (type != MessageType.Login && !_loggedIn)
                return new Message(MessageType.Error, "\"Chưa đăng nhập.\"");

            return type switch
            {
                MessageType.Login => HandleLogin(msg),
                MessageType.GetRooms => HandleGetRooms(),
                MessageType.GetSlots => HandleGetSlots(msg),
                MessageType.Book => HandleBook(msg),
                MessageType.Cancel => HandleCancel(msg),
                MessageType.GetMyBookings => HandleGetMyBookings(),
                _ => new Message(MessageType.Error, "\"Lệnh không xác định.\"")
            };
        }

        private Message HandleLogin(Message msg)
        {
            var p = JsonSerializer.Deserialize<dynamic>(msg.Payload);
            string phone = p.GetProperty("Phone").GetString();
            string name = p.GetProperty("Name").GetString();

            if (string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(name))
                return new Message(MessageType.LoginFail, "\"SĐT và Tên không được trống.\"");

            _phone = phone;
            _name = name;
            _loggedIn = true;
            Console.WriteLine($"[+] Login: {_name} ({_phone})");
            return new Message(MessageType.LoginOk, $"\"Xin chào, {_name}!\"");
        }

        private Message HandleGetRooms()
        {
            var rooms = _mgr.GetRooms();
            return new Message(MessageType.RoomList, JsonSerializer.Serialize(rooms));
        }

        private Message HandleGetSlots(Message msg)
        {
            var p = JsonSerializer.Deserialize<dynamic>(msg.Payload);
            string roomId = p.GetProperty("RoomId").GetString();
            string date = p.GetProperty("Date").GetString();

            var slots = _mgr.GetSlots();
            var result = new List<object>();
            foreach (var s in slots)
            {
                result.Add(new
                {
                    Slot = s,
                    IsBooked = _mgr.IsSlotBooked(roomId, s.SlotId, date),
                    BookedBy = _mgr.GetBookedBy(roomId, s.SlotId, date)
                });
            }
            return new Message(MessageType.SlotList, JsonSerializer.Serialize(result));
        }

        private Message HandleBook(Message msg)
        {
            var p = JsonSerializer.Deserialize<dynamic>(msg.Payload);
            string roomId = p.GetProperty("RoomId").GetString();
            string slotId = p.GetProperty("SlotId").GetString();
            string date = p.GetProperty("Date").GetString();

            var (ok, text, id) = _mgr.Book(roomId, slotId, date, _phone, _name);
            Console.WriteLine($"[Book] {_name} {roomId}/{slotId}/{date} → {(ok ? "OK" : "FAIL")}");

            var result = new { Success = ok, Message = text, BookingId = id };
            return new Message(ok ? MessageType.BookOk : MessageType.BookFail,
                JsonSerializer.Serialize(result));
        }

        private Message HandleCancel(Message msg)
        {
            var p = JsonSerializer.Deserialize<dynamic>(msg.Payload);
            string bookingId = p.GetProperty("BookingId").GetString();

            var (ok, text) = _mgr.Cancel(bookingId, _phone);
            Console.WriteLine($"[Cancel] {_name} {bookingId} → {(ok ? "OK" : "FAIL")}");
            return new Message(ok ? MessageType.CancelOk : MessageType.CancelFail,
                $"\"{text}\"");
        }

        private Message HandleGetMyBookings()
        {
            var list = _mgr.GetMyBookings(_phone);
            return new Message(MessageType.MyBookings, JsonSerializer.Serialize(list));
        }

        private void Send(Message msg)
        {
            var json = JsonSerializer.Serialize(msg);
            var bytes = Encoding.UTF8.GetBytes(json);
            _socket.Send(bytes);
        }

        private void Disconnect()
        {
            Console.WriteLine($"[-] Ngắt kết nối: {_phone ?? "unknown"}");
            try { _socket.Shutdown(SocketShutdown.Both); } catch { }
            _socket.Close();
        }
    }
}