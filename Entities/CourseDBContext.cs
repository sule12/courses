using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;
namespace Courses.Entities
{
    public class CourseDBContext : DbContext
    {
        public CourseDBContext(DbContextOptions<CourseDBContext> options) : base(options) { }
	
		public DbSet<Course> Courses { get; set; }
		public DbSet<Student> Students { get; set; }
		protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // setup 1-to-many between students & courses:
            modelBuilder.Entity<Student>().HasOne(c => c.Course).WithMany(m => m.Students).HasForeignKey(c => c.CourseId);

            // seed course:
            modelBuilder.Entity<Course>().HasData(
                new Course() { CourseId = 1, Name = "Humphrey", Instructor = "Bogart", StartDate = DateTime.UtcNow, RoomNumber = "4B11" },
                new Course() { CourseId = 2, Name = "Ingrid", Instructor = "Bergman", StartDate = DateTime.UtcNow, RoomNumber = "2B11" },
                new Course() { CourseId = 3, Name = "Keanu", Instructor = "Reeves", StartDate = DateTime.UtcNow, RoomNumber = "3B11" },
                new Course() { CourseId = 4, Name = "Carrie-Anne", Instructor = "Moss", StartDate = DateTime.UtcNow, RoomNumber = "5B11" },
                new Course() { CourseId = 5, Name = "John", Instructor = "Travolta", StartDate = DateTime.UtcNow, RoomNumber = "6B11" },
                new Course() { CourseId = 6, Name = "Uma", Instructor = "Thurman", StartDate = DateTime.UtcNow, RoomNumber = "7B11" }
            );
            // seeding student:
            modelBuilder.Entity<Student>().Property(s => s.Status).HasConversion<string>();
            modelBuilder.Entity<Student>().HasData(
                new Student() { StudentId = 1, StudentName = "Suleiman", Email = "suleiman@gmail.com", Status = StudentStatus.ConfirmationMessageNotSent, CourseId = 1 },
                new Student() { StudentId = 2, StudentName = "Mohammed", Email = "mohammed@gmail.com", Status = StudentStatus.ConfirmationMessageNotSent, CourseId = 2 },
                new Student() { StudentId = 3, StudentName = "Bashiru", Email = "bashiru@gmail.com" , Status = StudentStatus.ConfirmationMessageNotSent, CourseId = 3 },
                new Student() { StudentId = 4, StudentName = "Ibrahim", Email = "ibrahim@gmail.com", Status = StudentStatus.ConfirmationMessageNotSent, CourseId = 4 },
                new Student() { StudentId = 5, StudentName = "Alonge", Email = "alonge@gmail.com" , Status = StudentStatus.ConfirmationMessageNotSent , CourseId = 5 },
                new Student() { StudentId = 6, StudentName = "Busoye", Email = "busoye@gmail.com" , Status = StudentStatus.ConfirmationMessageNotSent, CourseId = 6 }
            
            );
 

          
        }
    }
}
