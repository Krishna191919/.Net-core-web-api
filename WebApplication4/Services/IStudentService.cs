namespace WebApplication4.Services;
using WebApplication4.DTO;
using WebApplication4.Entity;

public interface IStudentService
{
    Task<List<Student>> GetAllStudentsAsync();
    Task<Student> GetStudentByIdAsync(int id);
    Task<Student> CreateStudentAsync(Student student);
    Task<Student> UpdateStudentAsync(int id, Student student);
}
