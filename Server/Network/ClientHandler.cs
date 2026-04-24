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
        private readonly Socket socket;
        private readonly BookingManager mgr;
        private readonly byte[] buffer = new byte[4096];

        private string phone;
        private string name;
        private bool loggedIn;

        public ClientHandler(Socket socket, BookingManager mgr)
        {
            this.socket = socket;
            this.mgr = mgr;
        }

        public void Start()
        {
            socket.BeginReceive(buffer, 0, buffer.Length,
                SocketFlags.None, OnReceive, null);
        }
        private string cache = "";
        private void OnReceive(IAsyncResult ar)
        {
            try
            {
                int bytes = socket.EndReceive(ar);
                if (bytes <= 0) { Disconnect(); return; }

                cache += Encoding.UTF8.GetString(buffer, 0, bytes);

                while (cache.Contains("\n"))
                {
                    var index = cache.IndexOf("\n");
                    var json = cache.Substring(0, index).Trim();
                    cache = cache.Substring(index + 1);

                    var msg = JsonSerializer.Deserialize<Message>(json);
                    var resp = Dispatch(msg);
                    Send(resp);
                }

                socket.BeginReceive(buffer, 0, buffer.Length,
                    SocketFlags.None, OnReceive, null);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[!] Error: {ex.Message}");
                Disconnect();
            }
        }

        private Message Dispatch(Message msg)
        {
            var type = Enum.Parse<MessageType>(msg.Type);

            if (type != MessageType.Login && !loggedIn)
                return new Message(MessageType.Error, "\"Chua dang nhap.\"");

            return type switch
            {
                MessageType.Login => HandleLogin(msg),
                MessageType.GetRooms => HandleGetRooms(),
                MessageType.GetSlots => HandleGetSlots(msg),
                MessageType.Book => HandleBook(msg),
                MessageType.Cancel => HandleCancel(msg),
                MessageType.GetMyBookings => HandleGetMyBookings(),
                _ => new Message(MessageType.Error, "\"Lenh khong xac dinh.\"")
            };
        }

        private Message HandleLogin(Message msg)
        {
            var p = JsonSerializer.Deserialize<dynamic>(msg.Payload);
            string phone = p.GetProperty("Phone").GetString();
            string name = p.GetProperty("Name").GetString();

            if (string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(name))
                return new Message(MessageType.LoginFail, "\"So dien thoai va ten khong duoc de trong.\"");

            this.phone = phone;
            this.name = name;
            loggedIn = true;
            Console.WriteLine($"[+] Login: {name} ({phone})");
            return new Message(MessageType.LoginOk, $"\"Xin chao, {name}!\"");
        }

        private Message HandleGetRooms()
        {
            var rooms = mgr.GetRooms();
            return new Message(MessageType.RoomList, JsonSerializer.Serialize(rooms));
        }

        private Message HandleGetSlots(Message msg)
        {
            var p = JsonSerializer.Deserialize<dynamic>(msg.Payload);
            string roomId = p.GetProperty("RoomId").GetString();
            string date = p.GetProperty("Date").GetString();

            var slots = mgr.GetSlots();
            var result = new List<object>();
            foreach (var s in slots)
            {
                result.Add(new
                {
                    Slot = s,
                    IsBooked = mgr.IsSlotBooked(roomId, s.SlotId, date),
                    BookedBy = mgr.GetBookedBy(roomId, s.SlotId, date)
                });
            }
            Console.WriteLine($"Slots gửi về: {result.Count}");
            return new Message(MessageType.SlotList, JsonSerializer.Serialize(result));
        }

        private Message HandleBook(Message msg)
        {
            var p = JsonSerializer.Deserialize<dynamic>(msg.Payload);
            string roomId = p.GetProperty("RoomId").GetString();
            string slotId = p.GetProperty("SlotId").GetString();
            string date = p.GetProperty("Date").GetString();

            var (ok, text, id) = mgr.Book(roomId, slotId, date, phone, name);
            Console.WriteLine($"[Book] {name} {roomId}/{slotId}/{date} → {(ok ? "OK" : "FAIL")}");

            var result = new { Success = ok, Message = text, BookingId = id };
            return new Message(ok ? MessageType.BookOk : MessageType.BookFail,
                JsonSerializer.Serialize(result));
        }

        private Message HandleCancel(Message msg)
        {
            var p = JsonSerializer.Deserialize<dynamic>(msg.Payload);
            string bookingId = p.GetProperty("BookingId").GetString();

            var (ok, text) = mgr.Cancel(bookingId, phone);
            Console.WriteLine($"[Cancel] {name} {bookingId} → {(ok ? "OK" : "FAIL")}");
            return new Message(ok ? MessageType.CancelOk : MessageType.CancelFail,
                $"\"{text}\"");
        }

        private Message HandleGetMyBookings()
        {
            var list = mgr.GetMyBookings(phone);
            return new Message(MessageType.MyBookings, JsonSerializer.Serialize(list));
        }

        private void Send(Message msg)
        {
            var json = JsonSerializer.Serialize(msg);
            var bytes = Encoding.UTF8.GetBytes(json);
            socket.Send(bytes);
        }

        private void Disconnect()
        {
            Console.WriteLine($"[-] Ngat ket noi: {phone ?? "unknown"}");
            try { socket.Shutdown(SocketShutdown.Both); } catch { }
            socket.Close();
        }
    }
}