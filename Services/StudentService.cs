using Microsoft.EntityFrameworkCore;
using StudentGradeManagementApi.Data;
using StudentGradeManagementApi.DTOs;
using StudentGradeManagementApi.Models;

namespace StudentGradeManagementApi.Services
{
    public class StudentService : IStudentService
    {
        private readonly AppDbContext _context;

        public StudentService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<StudentResponseDto>> GetAllStudents()
        {
            var students = await _context.Students.ToListAsync();

            return students.Select(s => new StudentResponseDto
            {
                StudentId = s.StudentId,
                FirstName = s.FirstName,
                LastName = s.LastName,
                DateOfBirth = s.DateOfBirth,
                Email = s.Email,
                CreatedDate = s.CreatedDate
            });
        }

        public async Task<StudentResponseDto> GetStudentById(int id)
        {
            var student = await _context.Students.FindAsync(id);

            if (student == null)
                throw new Exception("Student not found.");

            return new StudentResponseDto
            {
                StudentId = student.StudentId,
                FirstName = student.FirstName,
                LastName = student.LastName,
                DateOfBirth = student.DateOfBirth,
                Email = student.Email,
                CreatedDate = student.CreatedDate
            };
        }

        public async Task<StudentResponseDto> CreateStudent(CreateStudentDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.FirstName) ||
                string.IsNullOrWhiteSpace(dto.LastName))
                throw new Exception("First name and Last name cannot be empty.");

            if (dto.DateOfBirth > DateTime.UtcNow)
                throw new Exception("Date of Birth cannot be future date.");

            if (await _context.Students.AnyAsync(s => s.Email == dto.Email))
                throw new Exception("Email already exists.");

            var student = new Student
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                DateOfBirth = dto.DateOfBirth,
                Email = dto.Email,
                CreatedDate = DateTime.UtcNow
            };

            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            return await GetStudentById(student.StudentId);
        }

        public async Task<StudentResponseDto> UpdateStudent(int id, UpdateStudentDto dto)
        {
            var student = await _context.Students.FindAsync(id);

            if (student == null)
                throw new Exception("Student not found.");

            if (dto.DateOfBirth > DateTime.UtcNow)
                throw new Exception("Date of Birth cannot be future date.");

            if (await _context.Students
                .AnyAsync(s => s.Email == dto.Email && s.StudentId != id))
                throw new Exception("Email already exists.");

            student.FirstName = dto.FirstName;
            student.LastName = dto.LastName;
            student.DateOfBirth = dto.DateOfBirth;
            student.Email = dto.Email;

            await _context.SaveChangesAsync();

            return await GetStudentById(id);
        }

        public async Task DeleteStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);

            if (student == null)
                throw new Exception("Student not found.");

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
        }
    }
}