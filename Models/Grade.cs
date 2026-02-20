using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using StudentGradeManagementApi.Models.Enums;

namespace StudentGradeManagementApi.Models
{
    public class Grade
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int GradeId { get; set; }

        [ForeignKey("Student")]
        public int StudentId { get; set; }

        [ForeignKey("Subject")]
        public int SubjectId { get; set; }

        [Required]
        public double Score { get; set; }

        public GradeLetter GradeLetter { get; set; }

        public Semester Semester { get; set; }

        public Student? Student { get; set; }
        public Subject? Subject { get; set; }
    }
}