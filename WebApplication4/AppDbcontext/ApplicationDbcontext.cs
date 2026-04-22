using Microsoft.EntityFrameworkCore;
namespace WebApplication4.AppDbcontext
{
    public class ApplicationDbcontext : DbContext
    {
        public ApplicationDbcontext(DbContextOptions<ApplicationDbcontext> options) : base(options)
        {
        }
        public DbSet<Entity.Student> Students { get; set; }
        public DbSet<Entity.Semester> Semesters { get; set; }
        public DbSet<Entity.Subject> Subjects { get; set; }
        public DbSet<Entity.Semestersubject> Semestersubjects { get; set; }
    }
}
