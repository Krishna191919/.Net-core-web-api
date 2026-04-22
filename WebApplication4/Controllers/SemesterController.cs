using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication4.AppDbcontext;
using WebApplication4.Entity;
using WebApplication4.DTO;

namespace WebApplication4.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SemesterController : ControllerBase
    {
        private readonly ApplicationDbcontext _dbcontext;
        public SemesterController(ApplicationDbcontext dbcontext)
        {
            _dbcontext = dbcontext;
        }
        [HttpPost("AddSemester")]
        public IActionResult Addsemester(SemesterDto semesterDto)
        {
            var semester = new Semester
            {
                SemesterName = semesterDto.SemesterName,

            };
            _dbcontext.Semesters.Add(semester);
            _dbcontext.SaveChanges();
            return Ok(semester);
        }
        [HttpGet("get-by-id")]
        public IActionResult GetSemesterById(int id)
        {
            var data = _dbcontext.Semesters
                .Where(s => s.SemesterId == id)
                .Select(s => new
                {
                    SemesterId = s.SemesterId,
                    SemesterName = s.SemesterName,

                    Subjects = _dbcontext.Semestersubjects
                        .Where(ss => ss.SemesterId == s.SemesterId)
                        .Select(ss => new
                        {
                            SubjectId = ss.Subject.SubjectId,
                            SubjectName = ss.Subject.SubjectName,
                            Description = ss.Subject.Description
                        })
                        .ToList()
                })
                .FirstOrDefault();

            if (data == null)
            {
                return NotFound("Semester not found");
            }

            return Ok(data);
        }


        [HttpDelete("DeleteSemester/{id}")]
        public IActionResult DeleteSemester(int id)
        {
            var semester = _dbcontext.Semesters.Find(id);
            if (semester == null)
            {
                return NotFound("Semester Not Found");
            }
            _dbcontext.Semesters.Remove(semester);
            _dbcontext.SaveChanges();
            return Ok(semester);
        }
    }
}
