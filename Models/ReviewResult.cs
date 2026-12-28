namespace ErrorDetectorAI.Models;

public record ReviewResult(
    string Cause,
    string FixedCode,
    Severity Severity
);