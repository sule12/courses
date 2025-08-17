using Courses.Entities;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;

namespace Courses.Controllers
{

	public class CourseController : Controller
	{
		private CourseDBContext _courseDBContext;


		public CourseController(CourseDBContext courseDBContext)
		{
			_courseDBContext = courseDBContext;
		}


		[HttpGet("/courses")]
		public IActionResult AllCourses()
		{
			var courses = _courseDBContext.Courses.ToList();
			return View("List", courses);
		}

		[HttpGet("/courses/add")]
		public IActionResult GetAddCourse()
		{
			return View("Add", new Course());
		}

		[HttpPost("/courses/add")]
		public IActionResult AddNewCourse(Course course)
		{
			if (ModelState.IsValid)
			{
				_courseDBContext.Courses.Add(course);
				_courseDBContext.SaveChanges();
				TempData["LastActionMessage"] = $"The course \"{course.Name}\" was successfully added";

				return RedirectToAction("AllCourses", "Course");
			}

			else
			{
				return View("Add", course);
			}

		}


	[HttpGet("/course/manage/{id}")]
		public IActionResult ManageCourseById(int id)
		{

			var course = _courseDBContext.Courses.Include(c => c.Students).FirstOrDefault(c => c.CourseId == id);
			if (course == null)
			{
				return NotFound();
			}
		
		
			if (course.Students == null)
			{
				course.Students = new List<Student>();
			}

			return View("Manage", course);
		}



		[HttpGet("/course/edit/{id}")]
		public IActionResult GetEditCourseById(int id)
		{

			var cs = _courseDBContext.Courses.Find(id);
			return View("Edit", cs);
		}


		[HttpPost("/course/edit/{id}")]
		public IActionResult PostEditCourseById(int courseId, Course course)
		{
			if (ModelState.IsValid)
			{
				_courseDBContext.Courses.Update(course);
				_courseDBContext.SaveChanges();
				TempData["LastActionMessage"] = $"The course \"{course.Name}\" was successfully updated";

		
				return RedirectToAction("Manage", new { courseId });
			
				
			}

			else
			{
				return View("edit", course);
			}
		}


		[HttpPost]
		public IActionResult AddStudent(int courseId, string studentName, string Email)
		{
			var course = _courseDBContext.Courses.Include(c => c.Students).FirstOrDefault(c => c.CourseId == courseId);
			if (course == null)
			{
				return NotFound();
			}
			var student = new Student
			{
				StudentName = studentName,
				Email = Email,
				Status = StudentStatus.ConfirmationMessageNotSent,
				CourseId = courseId
			};

			_courseDBContext.Students.Add(student);
			_courseDBContext.SaveChanges();
			return RedirectToAction("Manage", new { id = courseId });
		}



		[HttpPost]
		public IActionResult SendConfirmationEmails (int courseId)
		{
			var course = _courseDBContext.Courses.Include(c => c.Students).FirstOrDefault(c => c.CourseId == courseId);

			if( course == null)

			{
				TempData["ErrorMessage"] = "Course not found";
			}		

			foreach (var student in course.Students)
			{
				
				if (student.Status == StudentStatus.ConfirmationMessageNotSent)
				{
					var fromAddress = "healthyeatingssja@gmail.com";
					var toAddress = student.Email;
					var smtpClient = new SmtpClient("smtp.gmail.com")
					{
						Port = 587,
						Credentials = new NetworkCredential(fromAddress, "************"),
						EnableSsl = true

					};
					var mailMessage = new MailMessage()
					{
						From = new MailAddress(fromAddress),
						Subject = $"Enrollment Confirmation for {course.Name} required",
						Body = $"<h1>Hello {student.StudentName}</h1><p>Your request to enroll in the course: {course.Name} in room {course.RoomNumber} with instructor {course.Instructor}</p><p>We are pleased to have you in the course so if you could <a href='http://localhost:5184/course/manage/enroll/{student.StudentId}'>click to confirm your enrollment</a>as soon as possible that would be appreciated</p><p>Sincerly</p><p>{course.Instructor}",
						IsBodyHtml = true

					};

					mailMessage.To.Add(toAddress);
					smtpClient.Send(mailMessage);

					student.Status = StudentStatus.ConfirmationMessageSent;
					_courseDBContext.SaveChanges();
				}
			}
			TempData["SuccessMessage"] = "Confirmation mails sent";
			return RedirectToAction("Manage", new { id = courseId });
		}

		[HttpGet("/course/manage/enroll/{studentId}")]
		public IActionResult Enroll(int studentId)
		{
			var student = _courseDBContext.Students.FirstOrDefault(s => s.StudentId == studentId);
			if (student == null)
			{
				return NotFound();
			}

			return View("Enroll", student);
		}

		[HttpPost("/course/manage/enroll/{studentId}")]
		public IActionResult EnrollPost(int studentId, string status)
		{
			var student = _courseDBContext.Students.FirstOrDefault(s => s.StudentId == studentId);
			if (student == null)
			{
				return NotFound();
			}

			
			if (status == "EnrollmentConfirmed")
			{
				student.Status = StudentStatus.EnrollementConfirmed;
				_courseDBContext.SaveChanges();

				
				TempData["Message"] = "Thank you for confirming your enrollment!";
			}
			else if (status == "EnrollmentDeclined")
			{
				student.Status = StudentStatus.EnrollmentDeclined;
				_courseDBContext.SaveChanges();

			
				TempData["Message"] = "We're sorry to hear you declined for the confirmation. Thank you";
			}

			
			return RedirectToAction("ThankYou", new { studentId });
		}

		[HttpGet("/course/manage/thankyou/{studentId}")]
		public IActionResult ThankYou(int studentId)
		{
			var student = _courseDBContext.Students.FirstOrDefault(s => s.StudentId == studentId);
			if (student == null)
			{
				return NotFound();
			}

			return View("ThankYou", student);
		}

	}
}