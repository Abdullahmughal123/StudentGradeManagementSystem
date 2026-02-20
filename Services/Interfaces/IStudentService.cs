using StudentGradeManagementApi.DTOs;

namespace StudentGradeManagementApi.Services
{
    public interface IStudentService
    {
        Task<IEnumerable<StudentResponseDto>> GetAllStudents();

        Task<StudentResponseDto> GetStudentById(int id);

        Task<StudentResponseDto> CreateStudent(CreateStudentDto dto);

        Task<StudentResponseDto> UpdateStudent(int id, UpdateStudentDto dto);

        Task DeleteStudent(int id);
    }
}