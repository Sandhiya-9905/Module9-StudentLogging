using Microsoft.AspNetCore.Mvc;
using StudentLoggingAPI.Models;

namespace StudentLoggingAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        
        private readonly ILogger<StudentsController> _logger;

        
        private static List<Student> students = new List<Student>
        {
            new Student
            {
                Id = 1,
                Name = "Divya",
                Department = "CSE"
            },
            new Student
            {
                Id = 2,
                Name = "Priya",
                Department = "ECE"
            },
            new Student
            {
                Id = 3,
                Name = "Karthik",
                Department = "IT"
            }
        };

        
        public StudentsController(
            ILogger<StudentsController> logger)
        {
            _logger = logger;
        }

        // GET: api/students/1
        [HttpGet("{id:int}")]
        public IActionResult GetStudent(int id)
        {
            try
            {
                // Student by ID
                var student = students.FirstOrDefault(
                    s => s.Id == id
                );

                // Not found
                if (student == null)
                {
                    _logger.LogWarning(
                        "Student with ID {StudentId} was not found",
                        id
                    );

                    return NotFound("Student not found");
                }

                // Successfully retrieved
                _logger.LogInformation(
                    "Student with ID {StudentId} retrieved successfully",
                    id
                );

                return Ok(student);
            }
            catch (Exception ex)
            {
                // error
                _logger.LogError(
                    ex,
                    "Unexpected error occurred while retrieving student ID {StudentId}",
                    id
                );

                return StatusCode(
                    500,
                    "An unexpected error occurred"
                );
            }
        }

        // GET: api/students/test-error
        [HttpGet("test-error")]
        public IActionResult TestError()
        {
            try
            {
                // Simulate an unexpected error
                throw new InvalidOperationException(
                    "Simulated unexpected error"
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "An unexpected test error occurred"
                );

                return StatusCode(
                    500,
                    "An unexpected error occurred"
                );
            }
        }
    }
}