namespace ErrorDetectorAI.Models;

public class Review
{
    public int Id { get; set; }
    public string Language { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string ErrorText { get; set; } = string.Empty;
    public string? Cause { get; set; }
    public string? FixedCode { get; set; }
    public Severity Severity { get; set; }
    public ReviewStatus Status { get; set; } = ReviewStatus.Open;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public enum Severity { Low, Medium, High, Critical }
public enum ReviewStatus { Open, Resolved }