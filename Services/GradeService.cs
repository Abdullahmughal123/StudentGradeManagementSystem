using Microsoft.EntityFrameworkCore;
using StudentGradeManagementApi.Data;
using StudentGradeManagementApi.DTOs;
using StudentGradeManagementApi.Models;

namespace StudentGradeManagementApi.Services
{
    public class GradeService : IGradeService
    {
        private readonly AppDbContext _context;

        public GradeService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<GradeResponseDto>> GetAllGrades()
        {
            var grades = await _context.Grades
                .Include(g => g.Student)
                .Include(g => g.Subject)
                .ToListAsync();

            return grades.Select(MapToResponse);
        }

        public async Task<GradeResponseDto> GetGradeById(int id)
        {
            var grade = await _context.Grades
                .Include(g => g.Student)
                .Include(g => g.Subject)
                .FirstOrDefaultAsync(g => g.GradeId == id);

            if (grade == null)
                throw new Exception("Grade not found.");

            return MapToResponse(grade);
        }

        public async Task<GradeResponseDto> CreateGrade(CreateGradeDto dto)
        {
            if (dto.Score < 0 || dto.Score > 100)
                throw new Exception("Score must be between 0 and 100.");

            var studentExists = await _context.Students
                .AnyAsync(s => s.StudentId == dto.StudentId);

            if (!studentExists)
                throw new Exception("Student does not exist.");

            var subjectExists = await _context.Subjects
                .AnyAsync(s => s.SubjectId == dto.SubjectId);

            if (!subjectExists)
                throw new Exception("Subject does not exist.");

            var grade = new Grade
            {
                StudentId = dto.StudentId,
                SubjectId = dto.SubjectId,
                Score = dto.Score,
                GradeLetter = dto.GradeLetter,
                Semester = dto.Semester
            };

            _context.Grades.Add(grade);
            await _context.SaveChangesAsync();

            return await GetGradeById(grade.GradeId);
        }

        public async Task<GradeResponseDto> UpdateGrade(int id, UpdateGradeDto dto)
        {
            var grade = await _context.Grades.FindAsync(id);

            if (grade == null)
                throw new Exception("Grade not found.");

            if (dto.Score < 0 || dto.Score > 100)
                throw new Exception("Score must be between 0 and 100.");

            grade.Score = dto.Score;
            grade.GradeLetter = dto.GradeLetter;
            grade.Semester = dto.Semester;

            await _context.SaveChangesAsync();

            return await GetGradeById(id);
        }

        public async Task DeleteGrade(int id)
        {
            var grade = await _context.Grades.FindAsync(id);

            if (grade == null)
                throw new Exception("Grade not found.");

            _context.Grades.Remove(grade);
            await _context.SaveChangesAsync();
        }

        private static GradeResponseDto MapToResponse(Grade grade)
        {
            return new GradeResponseDto
            {
                GradeId = grade.GradeId,
                StudentId = grade.StudentId,
                StudentName = grade.Student != null
                    ? $"{grade.Student.FirstName} {grade.Student.LastName}"
                    : "",
                SubjectId = grade.SubjectId,
                SubjectName = grade.Subject?.SubjectName ?? "",
                Score = grade.Score,
                GradeLetter = grade.GradeLetter,
                Semester = grade.Semester
            };
        }
    }
}