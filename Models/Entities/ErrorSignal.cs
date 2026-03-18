namespace Backend.Models.Entities
{
    public class ErrorSystem
    {
        public int Id { get; set; }

        public string Station { get; set; } = string.Empty;

        public string Device { get; set; } = string.Empty;

        public string? ErrorName { get; set; }

        public long Timestamp { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}