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
        private readonly DataStore store;
        private readonly ReaderWriterLockSlim _lock = new ReaderWriterLockSlim();
        private List<Booking> bookings;

        private readonly List<Room> rooms = new List<Room>()
        {
            new Room { RoomId = "A101", Name = "Phong A101", Capacity = 30 },
            new Room { RoomId = "A102", Name = "Phong A102", Capacity = 25 },
            new Room { RoomId = "B201", Name = "Phong B201", Capacity = 40 },
            new Room { RoomId = "B202", Name = "Phong B202", Capacity = 35 },
        };

        private readonly List<TimeSlot> _slots = new List<TimeSlot>()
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
            this.store = store;
            bookings = store.LoadBookings();
        }

        public List<Room> GetRooms() => rooms;

        public List<TimeSlot> GetSlots() => _slots;

        public (bool ok, string msg, string bookingId) Book(
            string roomId, string slotId, string date,
            string phone, string name)
        {
            _lock.EnterWriteLock();
            try
            {
                bool conflict = bookings.Any(b =>
                    b.RoomId == roomId &&
                    b.SlotId == slotId &&
                    b.Date == date);

                if (conflict)
                    return (false, "Khung gio da duoc dat boi nguoi khac.", null);

                bool dup = bookings.Any(b =>
                    b.StudentPhone == phone &&
                    b.SlotId == slotId &&
                    b.Date == date);

                if (dup)
                    return (false, "Ban da dat khung gio nay roi.", null);

                var booking = new Booking
                {
                    BookingId = Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper(),
                    RoomId = roomId,
                    SlotId = slotId,
                    Date = date,
                    StudentPhone = phone,
                    StudentName = name,
                    CreatedAt = DateTime.Now
                };

                bookings.Add(booking);
                store.SaveBookings(bookings);

                return (true, "dat phong thanh cong!", booking.BookingId);
            }
            finally
            {
                _lock.ExitWriteLock();
            }
        }

        public (bool ok, string msg) Cancel(string bookingId, string phone)
        {
            _lock.EnterWriteLock();
            try
            {
                var booking = bookings.FirstOrDefault(b => b.BookingId == bookingId);

                if (booking == null)
                    return (false, "Khong tim thay booking.");

                if (booking.StudentPhone != phone)
                    return (false, "Ban khong co quyen huy booking nay.");

                bookings.Remove(booking);
                store.SaveBookings(bookings);

                return (true, "Huy dat phong thanh cong.");
            }
            finally
            {
                _lock.ExitWriteLock();
            }
        }

        public List<Booking> GetMyBookings(string phone)
        {
            _lock.EnterReadLock();
            try
            {
                return bookings
                    .Where(b => b.StudentPhone == phone)
                    .OrderBy(b => b.Date)
                    .ToList();
            }
            finally
            {
                _lock.ExitReadLock();
            }
        }

        public bool IsSlotBooked(string roomId, string slotId, string date)
        {
            _lock.EnterReadLock();
            try
            {
                return bookings.Any(b =>
                    b.RoomId == roomId &&
                    b.SlotId == slotId &&
                    b.Date == date);
            }
            finally
            {
                _lock.ExitReadLock();
            }
        }

        public string GetBookedBy(string roomId, string slotId, string date)
        {
            _lock.EnterReadLock();
            try
            {
                var booking = bookings.FirstOrDefault(b =>
                    b.RoomId == roomId &&
                    b.SlotId == slotId &&
                    b.Date == date);

                return booking != null ? booking.StudentName : null;
            }
            finally
            {
                _lock.ExitReadLock();
            }
        }
    }
}