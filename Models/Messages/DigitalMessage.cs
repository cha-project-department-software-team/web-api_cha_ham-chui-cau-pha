namespace Backend.Models.Messages
{
    public class DigitalData
    {
        public string? name { get; set; }
        public int status { get; set; }
        public int status_wire { get; set; }
        public long last_time_change { get; set; }
    }

    public class DigitalMessage
    {
        public long timestamp { get; set; }
        public List<DigitalData>? digital_data { get; set; }
    }
}