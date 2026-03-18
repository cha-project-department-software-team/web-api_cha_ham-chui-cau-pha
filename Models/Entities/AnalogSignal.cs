namespace Backend.Models.Entities
{
    public class AnalogSignal
    {
        public int Id { get; set; }

        public string Station { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public double Value { get; set; }

        public long Timestamp { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}