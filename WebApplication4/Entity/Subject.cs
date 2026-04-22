namespace WebApplication4.Entity
{
    public class Subject
    {
        public int SubjectId { get; set; }
        public string?SubjectName { get; set; }
        public string? Description { get; set; }
        public ICollection<Semestersubject>? Semestersubjects { get; set; }
    }
}
