namespace WebApplication4.Entity
{
    public class Student
    {
        public int StudentId { get; set; }
        public string? StudentName { get; set; }
        public int? SemesterId { get; set; }
        public Semester? Semester { get; set; }

    }
}
