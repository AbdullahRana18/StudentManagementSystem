namespace StudentManagementSystem.Models
{
    public class Enrollment
    {
        public int Id { get; set; }
        public int StudentId { get; set; } 
        public int CourseId { get; set; }
        public string ?Grade { get; set; } // e.g., A, B, C

        public Student ?Student { get; set; }
        public Course ?Course { get; set; }
    }
}