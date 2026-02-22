using AspAct.Models.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AspAct.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Models.Domain.Student> Students { get; set; }
        public DbSet<Models.Domain.Course> Courses { get; set; }
        public DbSet<Models.Domain.Enrollment> Enrollments { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           base.OnModelCreating(modelBuilder);
            
           modelBuilder.Entity<Enrollment>().HasKey(e => e.EnrollmentId);
            modelBuilder.Entity<Course>().HasKey(e => e.CourseId);
            modelBuilder.Entity<Student>().HasKey(e => e.StudentId);

      
            modelBuilder.Entity<Student>(entity =>
            {
                entity.HasKey(s => s.StudentId);

                entity.Property(s => s.StudentNo)
                      .IsRequired();

                entity.Property(s => s.Email)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.HasIndex(s => s.StudentNo).IsUnique();
                entity.HasIndex(s => s.Email).IsUnique();
            });

        
            modelBuilder.Entity<Course>(entity =>
            {
                entity.HasKey(c => c.CourseId);

                entity.Property(c => c.Code)
                      .IsRequired();

                entity.Property(c => c.Title)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(c => c.Units)
                      .IsRequired();

                entity.HasIndex(c => c.Code).IsUnique();
            });

            modelBuilder.Entity<Enrollment>(entity =>
            {
                entity.HasKey(e => e.EnrollmentId);

                entity.Property(e => e.Semester)
                      .IsRequired()
                      .HasMaxLength(20);

                entity.HasOne(e => e.Student)
                      .WithMany(s => s.Enrollments)
                      .HasForeignKey(e => e.StudentId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Course)
                      .WithMany(c => c.Enrollments)
                      .HasForeignKey(e => e.CourseId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(e => new { e.StudentId, e.CourseId })
                      .IsUnique();
            });
        }









    }

}

