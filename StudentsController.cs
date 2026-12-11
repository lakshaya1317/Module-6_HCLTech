
using Microsoft.AspNetCore.Mvc;
using StudentDirectoryAPI.Models;
using System.Collections.Generic;
using System.Linq;

namespace StudentDirectoryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private static List<Student> students = new List<Student>
        {
            new Student { Id = 1, Name = "Arun", Department = "ECE" },
            new Student { Id = 2, Name = "Priya", Department = "CSE" },
            new Student { Id = 3, Name = "Kumar", Department = "IT" }
        };

        private readonly ILogger<StudentsController> _logger;

        public StudentsController(ILogger<StudentsController> logger)
        {
            _logger = logger;
        }

        // GET: api/students
        [HttpGet]
        public ActionResult<List<Student>> GetStudents()
        {
            return Ok(students);
        }

        // GET: api/students/1
        [HttpGet("{id}")]
        public ActionResult<Student> GetStudentById(int id)
        {
            try
            {
                var student = students.FirstOrDefault(s => s.Id == id);

                if (student == null)
                {
                    _logger.LogWarning(
                        "Student with ID {StudentId} was not found", id);

                    return NotFound();
                }

                _logger.LogInformation(
                    "Student with ID {StudentId} retrieved successfully", id);

                return Ok(student);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex, "Unexpected error while retrieving student ID {StudentId}", id);

                return StatusCode(500, "An unexpected error occurred.");
            }
        }

        // POST: api/students
        [HttpPost]
        public ActionResult<Student> AddStudent(Student student)
        {
            students.Add(student);
            return CreatedAtAction(
                nameof(GetStudentById),
                new { id = student.Id },
                student
            );
        }

        // DELETE: api/students/1
        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                _logger.LogWarning(
                    "Cannot delete student. ID {StudentId} not found", id);

                return NotFound();
            }

            students.Remove(student);
            return Ok(student);
        }

        // GET: api/students/test-error
        [HttpGet("test-error")]
        public IActionResult TestError()
        {
            try
            {
                throw new InvalidOperationException("Simulated unexpected error.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected test error occurred.");

                return StatusCode(500, "An unexpected error occurred.");
            }
        }
    }
}
