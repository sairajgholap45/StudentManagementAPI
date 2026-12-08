
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using StudentManagementAPI.Data;
using StudentManagementAPI.Models;
using StudentManagementAPI.DTOs;

namespace StudentManagementAPI.Services
{
    public class StudentService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<StudentService> _logger;

        public StudentService(
     ApplicationDbContext context,
     IMapper mapper,
     ILogger<StudentService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }
        // Get all students
        public async Task<List<Student>> GetAllStudents()
        {
            _logger.LogInformation("Fetching all students");

            var students = await _context.Students.ToListAsync();

            _logger.LogInformation(
                "Successfully fetched {Count} students", students.Count);

            return students;
        }

        // Get student by ID
        public async Task<Student?> GetStudentById(int id)
        {
            _logger.LogInformation("Fetching student with ID: {Id}", id);

            var student = await _context.Students.FindAsync(id);

            if (student == null)
            {
                _logger.LogWarning("Student with ID {Id} was not found", id);
                return null;
            }

            _logger.LogInformation("Student with ID {Id} fetched successfully", id);

            return student;
        }

        // Add student
        public async Task<Student> AddStudent(CreateStudentDto studentDto)
        {
            _logger.LogInformation("Adding a new student: {Name}", studentDto.Name);

            var student = _mapper.Map<Student>(studentDto);

            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            _logger.LogInformation(
                "Student added successfully with ID: {Id}", student.Id);

            return student;
        }

        // Update student
        public async Task<Student?> UpdateStudent(int id, UpdateStudentDto studentDto)
        {
            _logger.LogInformation("Updating student with ID: {Id}", id);

            var student = await _context.Students.FindAsync(id);

            if (student == null)
            {
                _logger.LogWarning("Cannot update. Student with ID {Id} was not found", id);
                return null;
            }

            _mapper.Map(studentDto, student);

            await _context.SaveChangesAsync();

            _logger.LogInformation("Student with ID {Id} updated successfully", id);

            return student;
        }

        // Delete student
        public async Task<bool> DeleteStudent(int id)
        {
            _logger.LogInformation("Deleting student with ID: {Id}", id);

            var student = await _context.Students.FindAsync(id);

            if (student == null)
            {
                _logger.LogWarning(
                    "Cannot delete. Student with ID {Id} was not found", id);

                return false;
            }

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();

            _logger.LogInformation(
                "Student with ID {Id} deleted successfully", id);

            return true;
        }
    }
}
 