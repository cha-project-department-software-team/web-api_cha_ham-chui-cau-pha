
public class DigitalSignal
{
    public int Id { get; set; }

    public string Station { get; set; } = string.Empty;
    public string Device { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;

    public int Status { get; set; }
    public int StatusWire { get; set; }

    public long Timestamp { get; set; }
    public DateTime CreatedAt { get; set; }

    // ===== Error Config (được set từ Web API) =====
    public bool IsErrorActive { get; set; } = false;    // có kích hoạt lỗi hay không
    public int ErrorLevel { get; set; } = 0;            // mức độ lỗi (ví dụ: 0 = ignore, 1 = warning, 2 = critical)
    public string? ErrorCode { get; set; }              // tên lỗi
    public string? ErrorDescription { get; set; }           // mô tả lỗi
    public int ErrorTriggerStatus { get; set; } = 3;    // trạng thái gây lỗi (ví dụ: 1 = ON ,2,0) , 3 là không sử dụng
}