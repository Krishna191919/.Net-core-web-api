using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication4.AppDbcontext;
using WebApplication4.Entity;
using WebApplication4.DTO;
namespace WebApplication4.Controllers

{
    [Route("api/[controller]")]
    [ApiController]
    public class SubjectController : ControllerBase
    {
        private readonly ApplicationDbcontext _dbcontext;
        public SubjectController(ApplicationDbcontext dbcontext)
        {
            _dbcontext = dbcontext;
        }
        [HttpPost]
        public IActionResult AddSubject(SubjectDto subjectDto)
        {
            var subject = new Subject
            {
                SubjectName = subjectDto.SubjectName,
                Description = subjectDto.SubjectDescription
            };
            _dbcontext.Subjects.Add(subject);
            _dbcontext.SaveChanges();
            return Ok(subject);
        }
         [HttpGet]
         public IActionResult GetSubject(SubjectDto subjectDto)
        {
            var subject = _dbcontext.Subjects.ToList();
            return Ok(subject);
        }
        [HttpDelete]
        public IActionResult DeleteSubject(int id)
        {
            var subject = _dbcontext.Subjects.Find(id);
            if (subject == null)
            {
                return NotFound("Subject Not Found");
            }
            _dbcontext.Subjects.Remove(subject);
            _dbcontext.SaveChanges();
            return Ok("Subject Deleted Successfully");


        }

    }
}