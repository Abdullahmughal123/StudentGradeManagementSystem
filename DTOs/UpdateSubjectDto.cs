using System.ComponentModel.DataAnnotations;

namespace StudentGradeManagementApi.DTOs
{
    public class UpdateSubjectDto
    {
        [Required]
        public string SubjectName { get; set; } = string.Empty;

        [Required]
        public string SubjectCode { get; set; } = string.Empty;

        [Required]
        public int CreditHours { get; set; }
    }
}