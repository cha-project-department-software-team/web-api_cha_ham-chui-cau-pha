namespace Backend.Models.Entities
{
    public class ErrorLogs
    {
        public int Id { get; set; }
        public string Station { get; set; } = string.Empty;
        public string Device { get; set; } = string.Empty;
        public string ? ErrorCode { get; set; }
        public string ? ErrorDescription { get; set; }
        public int ErrorLevel { get; set; }
        public int ProcessStatus { get; set; } // 0: chưa xử lý, 1: đang xử lý, 2: đã xử lý
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }


    }
}
