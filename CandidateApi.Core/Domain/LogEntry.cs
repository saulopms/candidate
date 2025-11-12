using System;

namespace CandidateApi.Core.Domain;

public class LogEntry
{
    public int Id { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public string Message { get; set; } = null!;
    public string? StackTrace { get; set; }
}