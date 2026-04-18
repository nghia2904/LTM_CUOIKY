namespace Shared.Models
{
    public class TimeSlot
    {
        public string SlotId { get; set; } = "";
        public string RoomId { get; set; } = "";
        public string Date { get; set; } = "";
        public string StartTime { get; set; } = "";
        public string EndTime { get; set; } = "";
        public bool IsBooked { get; set; } = false;
    }
}