namespace HRM.Profile.API.Common;

public class PagedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => PageSize > 0 ? (int)Math.Ceiling((double)TotalCount / PageSize) : 0;
}

public class ErrorResponse
{
    public int StatusCode { get; set; }
    public string MsgCode { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public object? Errors { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
