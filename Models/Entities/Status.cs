namespace Backend.Models.Entities
{
    public class Status
    {
        public int Id { get; set; }

        public string Station { get; set; } = string.Empty;

        public string Device { get; set; } = string.Empty;

        public string StatusName { get; set; } = string.Empty;

        public long Timestamp { get; set; }

        public DateTime CreatedAt { get; set; }

        // thời điểm backend nhận được heartbeat cuối
        public DateTime LastSeen { get; set; }

        // trạng thái online/offline
        public bool IsOnline { get; set; }
    }
}