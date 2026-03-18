namespace Backend.Models.Messages
{
    public class ErrorMessage
    {
        public long timestamp { get; set; }

        public string station { get; set; } = string.Empty;

        public string device { get; set; } = string.Empty;

        public string? error { get; set; }

        public string? solved { get; set; }
    }
}