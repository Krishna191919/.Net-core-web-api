using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication4.AppDbcontext;
using WebApplication4.DTO;
using WebApplication4.Entity;

namespace WebApplication4.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
       private readonly ApplicationDbcontext _dbcontext;
        public StudentController(ApplicationDbcontext dbcontext)
        {
            _dbcontext = dbcontext;
        }
        [HttpPost("AddStudent")]
        public IActionResult AddStudent(StudentDto studentDto)
        {
            var semesterExists = _dbcontext.Semesters.Any(s => s.SemesterId == studentDto.SemesterId);
            if (!semesterExists) return BadRequest("SemesterId invalid");

            var student = new Student
            {
                StudentName = studentDto.StudentName,
                SemesterId = studentDto.SemesterId
            };

            _dbcontext.Students.Add(student);
            _dbcontext.SaveChanges();
            return Ok(student);
        }

        [HttpGet("getby-id")]
        public IActionResult GetStudentById(int id)
        {
            var student = _dbcontext.Students
                .Include(s => s.Semester)
                .Where(s => s.StudentId == id)
                .Select(s => new
                {
                    StudentId = s.StudentId,
                    StudentName = s.StudentName,

                    SemesterId = s.Semester.SemesterId,
                    SemesterName = s.Semester.SemesterName,

                    Subjects = _dbcontext.Semestersubjects
                        .Where(ss => ss.SemesterId == s.SemesterId)
                        .Select(ss => new
                        {
                            SubjectId = ss.Subject.SubjectId,
                            SubjectName = ss.Subject.SubjectName,
                            SubjectDescription = ss.Subject.Description
                        })
                        .ToList()
                })
                .FirstOrDefault();

            if (student == null)
            {
                return NotFound(new { message = "Student not found" });
            }

            return Ok(student);
        }

        [HttpDelete("delete-by-id")]
        public IActionResult DeleteStudentById(int id)
        {
            var student = _dbcontext.Students.Find(id);
            if (student == null)
            {
                return NotFound("Student not found");
            }
            _dbcontext.Students.Remove(student);
            _dbcontext.SaveChanges();
            return Ok(student);
        }

    }
}
