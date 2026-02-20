using StudentGradeManagementApi.Models.Enums;

namespace StudentGradeManagementApi.DTOs
{
    public class GradeResponseDto
    {
        public int GradeId { get; set; }

        public int StudentId { get; set; }

        public string StudentName { get; set; } = string.Empty;

        public int SubjectId { get; set; }

        public string SubjectName { get; set; } = string.Empty;

        public double Score { get; set; }

        public GradeLetter GradeLetter { get; set; }

        public Semester Semester { get; set; }
    }
}