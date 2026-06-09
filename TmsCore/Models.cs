// ---- EXERCISE 3 (PART 1) ----
// Immutable by design — the logging pipeline cannot corrupt this
public record EnrollmentRecord(string StudentId, string CourseCode, DateTime EnrolledAt);

// ---- EXERCISE 3 (PART 2) ----
public class Course {

    required string Code { get; init; }

    public required string Title 
    {
        get;
        set => field = !string.IsNullOrWhiteSpace(value) ? value : throw new ArgumentException("Title cannot be empty or whitespace.", nameof(value));
    }
// C# 14 Auto-property validation using 'field' public int Capacity
    
    public int Capacity
    {
        get;
        set => field = value > 0 ? value : throw new ArgumentOutOfRangeException(nameof(value), "System constraint: Capacity must be greater than zero.");
    }
    public int EnrolledCount { get; set; }
}