using Courses.Entities;
using Microsoft.Extensions.Hosting;
using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata;

namespace Courses.Entities
{

    public class Course
    {
        public int CourseId { get; set; }
        [Required(ErrorMessage = "name of course is required")]            
        public string? Name { get; set; }
        [Required(ErrorMessage = "name of instructor is required")]
        public string? Instructor { get; set; }
        [Required(ErrorMessage = "start date of course is required")]
        public DateTime? StartDate { get; set; }
        [Required(ErrorMessage = "room number is required")]
		[RegularExpression(@"^\d[A-Z]\d{2}$", ErrorMessage = "Room number must be in the format: a single digit, a single capital letter, and 2 digits (e.g., 3G11, 1C07).")]
		public string? RoomNumber { get; set; }
        public ICollection<Student>? Students { get; set; } 
    }

	

}


