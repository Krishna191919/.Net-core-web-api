namespace WebApplication4.Entity
{
    public class Semestersubject

    {
        public int SemestersubjectId { get; set; }
        public int SubjectId { get; set; }
        public required Subject Subject { get; set; }

        public int SemesterId { get; set; }
        public Semester? Semester { get; set; }
    }
}
