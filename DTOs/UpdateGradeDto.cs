using System.ComponentModel.DataAnnotations;
using StudentGradeManagementApi.Models.Enums;

namespace StudentGradeManagementApi.DTOs
{
    public class UpdateGradeDto
    {
        [Required]
        public double Score { get; set; }

        [Required]
        public GradeLetter GradeLetter { get; set; }

        [Required]
        public Semester Semester { get; set; }
    }
}