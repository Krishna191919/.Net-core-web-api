namespace WebApplication4.Entity
{
    public class Semester
    {
        public int? SemesterId { get; set; }
        public string? SemesterName { get; set; }
        public  ICollection<Student>? Students { get; set; }
    }
}
