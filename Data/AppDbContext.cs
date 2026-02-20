using Microsoft.EntityFrameworkCore;
using StudentGradeManagementApi.Models;

namespace StudentGradeManagementApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<Grade> Grades { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // -----------------------
            // UNIQUE CONSTRAINTS
            // -----------------------

            modelBuilder.Entity<Student>()
                .HasIndex(s => s.Email)
                .IsUnique();

            modelBuilder.Entity<Subject>()
                .HasIndex(s => s.SubjectCode)
                .IsUnique();

            // -----------------------
            // ENUM AS STRING
            // -----------------------

            modelBuilder.Entity<Grade>()
                .Property(g => g.GradeLetter)
                .HasConversion<string>();

            modelBuilder.Entity<Grade>()
                .Property(g => g.Semester)
                .HasConversion<string>();

            // -----------------------
            // RELATIONSHIPS
            // -----------------------

            modelBuilder.Entity<Grade>()
                .HasOne(g => g.Student)
                .WithMany(s => s.Grades)
                .HasForeignKey(g => g.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Grade>()
                .HasOne(g => g.Subject)
                .WithMany(s => s.Grades)
                .HasForeignKey(g => g.SubjectId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}