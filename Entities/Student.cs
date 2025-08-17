using Courses.Entities;
using System.ComponentModel.DataAnnotations;

namespace Courses.Entities
{
    public enum StudentStatus
    {
        ConfirmationMessageNotSent,
        ConfirmationMessageSent,
        EnrollementConfirmed,
        EnrollmentDeclined
    }
    public class Student
    {

        public int StudentId { get; set; }
        [Required(ErrorMessage = "name of student is required")]
        public string? StudentName { get; set; }
        [Required(ErrorMessage = "email of student is required")]
		[EmailAddress(ErrorMessage = "Invalid email format.")]
		public string? Email { get; set; }

        public StudentStatus Status { get; set; } = StudentStatus.ConfirmationMessageNotSent;
        [Required(ErrorMessage = "course of student is required")]

        public int? CourseId { get; set; }
        public Course? Course { get; set; }
    }

}



