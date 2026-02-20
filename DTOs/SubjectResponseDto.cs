namespace StudentGradeManagementApi.DTOs
{
    public class SubjectResponseDto
    {
        public int SubjectId { get; set; }

        public string SubjectName { get; set; } = string.Empty;

        public string SubjectCode { get; set; } = string.Empty;

        public int CreditHours { get; set; }
    }
}