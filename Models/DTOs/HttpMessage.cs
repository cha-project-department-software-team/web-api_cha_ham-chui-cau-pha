namespace Backend.Models.DTOs
{
    public class UpdateErrorRuleDto
    {
        public string Station { get; set; } = "";
        public string Device { get; set; } = "";
        public string Name { get; set; } = "";

        public int ErrorTriggerStatus { get; set; }
    }
}
