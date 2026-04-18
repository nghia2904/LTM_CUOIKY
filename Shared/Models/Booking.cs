namespace Shared.Models
{
    public class Booking
    {
        public string BookingId { get; set; } = "";
        public string RoomId { get; set; } = "";
        public string SlotId { get; set; } = "";
        public string Date { get; set; } = "";
        public string StudentPhone { get; set; } = "";
        public string StudentName { get; set; } = "";
        public DateTime CreatedAt { get; set; }
    }
}