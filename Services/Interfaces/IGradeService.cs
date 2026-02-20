using StudentGradeManagementApi.DTOs;

namespace StudentGradeManagementApi.Services
{
    public interface IGradeService
    {
        Task<IEnumerable<GradeResponseDto>> GetAllGrades();

        Task<GradeResponseDto> GetGradeById(int id);

        Task<GradeResponseDto> CreateGrade(CreateGradeDto dto);

        Task<GradeResponseDto> UpdateGrade(int id, UpdateGradeDto dto);

        Task DeleteGrade(int id);
    }
}