using System.ComponentModel.DataAnnotations;
using StudentGradeManagementApi.Models.Enums;

namespace StudentGradeManagementApi.DTOs
{
    public class CreateGradeDto
    {
        [Required]
        public int StudentId { get; set; }

        [Required]
        public int SubjectId { get; set; }

        [Required]
        public double Score { get; set; }

        [Required]
        public GradeLetter GradeLetter { get; set; }

        [Required]
        public Semester Semester { get; set; }
    }
}