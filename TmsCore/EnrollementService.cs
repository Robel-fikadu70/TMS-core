public delegate void EnrollmentListener(Student student);

public class EnrollmentService
{
    public Action<Student>? Listener { get; set; }

    public EnrollmentRecord ProcessRegistration(Student? student, Course? course)
    {
        // TODO 1: Guard clauses
        if (student is null)
            throw new ArgumentNullException(nameof(student));

        if (course is null)
            throw new ArgumentNullException(nameof(course));

        if (course.Capacity <= 0 || course.EnrolledCount >= course.Capacity)
            throw new InvalidOperationException("Course is full or invalid capacity.");

        // TODO 2: Switch expression for academic standing
        string standing = student.GPA switch
        {
            >= 3.5m => "Honors",
            >= 2.5m => "Good Standing",
            _ => "Academic Warning",
        };

        Console.WriteLine($"{student.Name} is in {standing}.");

        // TODO 3: Return new EnrollmentRecord
        return new EnrollmentRecord(student.Id, course.Code, DateTime.UtcNow);
    }

    public void FinalizeEnrollment(Student student)
    {
        Console.WriteLine("Persisting to database...");
        if (Listener != null)
        {
            Listener(student);
        }
    }
}
