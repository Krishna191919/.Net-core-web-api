using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication4.AppDbcontext;
using WebApplication4.Entity;

namespace WebApplication4.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SemesterSubjectController : ControllerBase
    {
        private readonly ApplicationDbcontext _dbcontext;

        public SemesterSubjectController(ApplicationDbcontext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        [HttpPost("add")]
        public IActionResult AddSemesterSubject(int semesterId, int subjectId)
        {
            var semester = _dbcontext.Semesters.Find(semesterId);
            if (semester == null)
                return NotFound("Semester not found");

            var subject = _dbcontext.Subjects.Find(subjectId);
            if (subject == null)
                return NotFound("Subject not found");

            // create join
            var semesterSubject = new Semestersubject
            {
                SemesterId = semesterId,
                Semester = semester,
                SubjectId = subjectId,
                Subject = subject
            };

            _dbcontext.Semestersubjects.Add(semesterSubject);
            _dbcontext.SaveChanges();

            return Ok("Subject linked to Semester successfully");
        }

        [HttpGet("get")]
        public IActionResult GetAll()
        {
            var data = _dbcontext.Semestersubjects
                .Include(ss => ss.Semester)
                .Include(ss => ss.Subject)
                .Select(ss => new
                {
                    SemesterSubjectId = ss.SemestersubjectId,
                    SemesterId = ss.Semester.SemesterId,
                    SemesterName = ss.Semester.SemesterName,
                    SubjectId = ss.Subject.SubjectId,
                    SubjectName = ss.Subject.SubjectName,
                    SubjectDescription = ss.Subject.Description
                })
                .ToList();

            return Ok(data);
        }

        // DELETE: api/SemesterSubject/delete/5
        [HttpDelete("delete-by-id")]
        public IActionResult Delete(int id)
        {
            var data = _dbcontext.Semestersubjects.Find(id);
            if (data == null)
                return NotFound();

            _dbcontext.Semestersubjects.Remove(data);
            _dbcontext.SaveChanges();

            return Ok("Deleted successfully");
        }
    }
}
