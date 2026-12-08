
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using StudentManagementAPI.Services;
using StudentManagementAPI.DTOs;

namespace StudentManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class StudentsController : ControllerBase
    {
        private readonly StudentService _studentService;

        public StudentsController(StudentService studentService)
        {
            _studentService = studentService;
        }

        // GET: api/Students
        // All authenticated users can view students
        [HttpGet]
        public async Task<IActionResult> GetStudents()
        {
            var students = await _studentService.GetAllStudents();
            return Ok(students);
        }

        // POST: api/Students
        // Only Admin can add students
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> AddStudent(CreateStudentDto studentDto)
        {
            var student = await _studentService.AddStudent(studentDto);
            return Ok(student);
        }

        // PUT: api/Students/1
        // Only Admin can update students
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudent(
            int id, UpdateStudentDto studentDto)
        {
            var student = await _studentService.UpdateStudent(id, studentDto);

            if (student == null)
            {
                return NotFound("Student not found");
            }

            return Ok(student);
        }

        // DELETE: api/Students/1
        // Only Admin can delete students
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var result = await _studentService.DeleteStudent(id);

            if (!result)
            {
                return NotFound("Student not found");
            }

            return Ok("Student deleted successfully");
        }

        // GET: api/Students/1
        // All authenticated users can view a student by ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetStudentById(int id)
        {
            var student = await _studentService.GetStudentById(id);

            if (student == null)
            {
                return NotFound("Student not found");
            }

            return Ok(student);
        }
    }
}
