using StudentGradeManagementApi.DTOs;

namespace StudentGradeManagementApi.Services
{
    public interface ISubjectService
    {
        Task<IEnumerable<SubjectResponseDto>> GetAllSubjects();

        Task<SubjectResponseDto> GetSubjectById(int id);

        Task<SubjectResponseDto> CreateSubject(CreateSubjectDto dto);

        Task<SubjectResponseDto> UpdateSubject(int id, UpdateSubjectDto dto);

        Task DeleteSubject(int id);
    }
}