using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Shared.Models;
using Server.Data;

namespace Server.Services
{
    public class BookingManager
    {
        private readonly DataStore _store;
        private readonly ReaderWriterLockSlim _lock = new();
        private List<Booking> _bookings;

        private readonly List<Room> _rooms = new()
        {
            new Room { RoomId = "A101", Name = "Phòng máy A101", Capacity = 30 },
            new Room { RoomId = "A102", Name = "Phòng máy A102", Capacity = 25 },
            new Room { RoomId = "B201", Name = "Phòng máy B201", Capacity = 40 },
            new Room { RoomId = "B202", Name = "Phòng máy B202", Capacity = 35 },
        };

        private readonly List<TimeSlot> _slots = new()
        {
            new TimeSlot { SlotId = "T1", StartTime = "07:00", EndTime = "08:30" },
            new TimeSlot { SlotId = "T2", StartTime = "08:45", EndTime = "10:15" },
            new TimeSlot { SlotId = "T3", StartTime = "10:30", EndTime = "12:00" },
            new TimeSlot { SlotId = "T4", StartTime = "13:00", EndTime = "14:30" },
            new TimeSlot { SlotId = "T5", StartTime = "14:45", EndTime = "16:15" },
            new TimeSlot { SlotId = "T6", StartTime = "16:30", EndTime = "18:00" },
        };

        public BookingManager(DataStore store)
        {
            _store = store;
            _bookings = _store.LoadBookings();
        }

        public List<Room> GetRooms() => _rooms;

        public List<TimeSlot> GetSlots() => _slots;

        public (bool ok, string msg, string bookingId) Book(
            string roomId, string slotId, string date,
            string phone, string name)
        {
            _lock.EnterWriteLock();
            try
            {
                // Kiểm tra slot đã bị đặt chưa
                bool conflict = _bookings.Any(b =>
                    b.RoomId == roomId &&
                    b.SlotId == slotId &&
                    b.Date == date);
                if (conflict)
                    return (false, "Khung giờ này đã được đặt.", null);

                // Kiểm tra sinh viên đặt trùng slot
                bool dup = _bookings.Any(b =>
                    b.StudentPhone == phone &&
                    b.SlotId == slotId &&
                    b.Date == date);
                if (dup)
                    return (false, "Bạn đã đặt phòng khung giờ này rồi.", null);

                var booking = new Booking
                {
                    BookingId = Guid.NewGuid().ToString("N")[..8].ToUpper(),
                    RoomId = roomId,
                    SlotId = slotId,
                    Date = date,
                    StudentPhone = phone,
                    StudentName = name,
                    CreatedAt = DateTime.Now
                };
                _bookings.Add(booking);
                _store.SaveBookings(_bookings);
                return (true, "Đặt phòng thành công!", booking.BookingId);
            }
            finally { _lock.ExitWriteLock(); }
        }

        public (bool ok, string msg) Cancel(string bookingId, string phone)
        {
            _lock.EnterWriteLock();
            try
            {
                var booking = _bookings.FirstOrDefault(b => b.BookingId == bookingId);
                if (booking == null)
                    return (false, "Không tìm thấy booking.");
                if (booking.StudentPhone != phone)
                    return (false, "Bạn không có quyền huỷ booking này.");

                _bookings.Remove(booking);
                _store.SaveBookings(_bookings);
                return (true, "Huỷ đặt phòng thành công.");
            }
            finally { _lock.ExitWriteLock(); }
        }

        public List<Booking> GetMyBookings(string phone)
        {
            _lock.EnterReadLock();
            try
            {
                return _bookings
                    .Where(b => b.StudentPhone == phone)
                    .OrderBy(b => b.Date)
                    .ToList();
            }
            finally { _lock.ExitReadLock(); }
        }

        public bool IsSlotBooked(string roomId, string slotId, string date)
        {
            _lock.EnterReadLock();
            try
            {
                return _bookings.Any(b =>
                    b.RoomId == roomId &&
                    b.SlotId == slotId &&
                    b.Date == date);
            }
            finally { _lock.ExitReadLock(); }
        }

        public string GetBookedBy(string roomId, string slotId, string date)
        {
            _lock.EnterReadLock();
            try
            {
                return _bookings.FirstOrDefault(b =>
                    b.RoomId == roomId &&
                    b.SlotId == slotId &&
                    b.Date == date)?.StudentName;
            }
            finally { _lock.ExitReadLock(); }
        }
    }
}