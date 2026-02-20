using Microsoft.EntityFrameworkCore;
using StudentGradeManagementApi.Data;
using StudentGradeManagementApi.DTOs;
using StudentGradeManagementApi.Models;

namespace StudentGradeManagementApi.Services
{
    public class SubjectService : ISubjectService
    {
        private readonly AppDbContext _context;

        public SubjectService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<SubjectResponseDto>> GetAllSubjects()
        {
            var subjects = await _context.Subjects.ToListAsync();

            return subjects.Select(s => new SubjectResponseDto
            {
                SubjectId = s.SubjectId,
                SubjectName = s.SubjectName,
                SubjectCode = s.SubjectCode,
                CreditHours = s.CreditHours
            });
        }

        public async Task<SubjectResponseDto> GetSubjectById(int id)
        {
            var subject = await _context.Subjects.FindAsync(id);

            if (subject == null)
                throw new Exception("Subject not found.");

            return new SubjectResponseDto
            {
                SubjectId = subject.SubjectId,
                SubjectName = subject.SubjectName,
                SubjectCode = subject.SubjectCode,
                CreditHours = subject.CreditHours
            };
        }

        public async Task<SubjectResponseDto> CreateSubject(CreateSubjectDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.SubjectName))
                throw new Exception("Subject name cannot be empty.");

            if (dto.CreditHours <= 0)
                throw new Exception("Credit hours must be greater than 0.");

            if (await _context.Subjects.AnyAsync(s => s.SubjectCode == dto.SubjectCode))
                throw new Exception("Subject code already exists.");

            var subject = new Subject
            {
                SubjectName = dto.SubjectName,
                SubjectCode = dto.SubjectCode,
                CreditHours = dto.CreditHours
            };

            _context.Subjects.Add(subject);
            await _context.SaveChangesAsync();

            return await GetSubjectById(subject.SubjectId);
        }

        public async Task<SubjectResponseDto> UpdateSubject(int id, UpdateSubjectDto dto)
        {
            var subject = await _context.Subjects.FindAsync(id);

            if (subject == null)
                throw new Exception("Subject not found.");

            if (dto.CreditHours <= 0)
                throw new Exception("Credit hours must be greater than 0.");

            if (await _context.Subjects
                .AnyAsync(s => s.SubjectCode == dto.SubjectCode && s.SubjectId != id))
                throw new Exception("Subject code already exists.");

            subject.SubjectName = dto.SubjectName;
            subject.SubjectCode = dto.SubjectCode;
            subject.CreditHours = dto.CreditHours;

            await _context.SaveChangesAsync();

            return await GetSubjectById(id);
        }

        public async Task DeleteSubject(int id)
        {
            var subject = await _context.Subjects.FindAsync(id);

            if (subject == null)
                throw new Exception("Subject not found.");

            _context.Subjects.Remove(subject);
            await _context.SaveChangesAsync();
        }
    }
}