using ITI_MVC.Models;
using ITI_MVC.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ITI_MVC.Controllers;
public class CoursesController : Controller
{
	List<Course> courses =
	[
		new()
		{
			Id = 1, Name = "ASP.NET Core", Description = "Learn ASP.NET Core", Category = Category.Programming,
			StartDate = new DateTime(2025, 8, 1), EndDate = new DateTime(2025, 12, 1), IsActive = true
		},
		new()
		{
			Id = 2, Name = "Data Science", Description = "Introduction to Data Science",
			Category = Category.DataScience, StartDate = new DateTime(2025, 9, 1), EndDate = new DateTime(2025, 11, 1),
			IsActive = true
		},
		new()
		{
			Id = 3, Name = "Graphic Design", Description = "Learn Graphic Design", Category = Category.Design,
			StartDate = new DateTime(2025, 8, 15), EndDate = new DateTime(2025, 10, 15), IsActive = false
		}
	];

	public IActionResult Index(string? category = null)
	{
		if (category != null)
		{
			courses = courses.Where(c => c.Category.ToString().Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();
		}

		ViewBag.SelectedCategory = category;

		return View(courses);
	}

	public IActionResult GetById(int id)
	{
		var course = courses.FirstOrDefault(c => c.Id == id);
		if (course == null)
		{
			return NotFound();
		}

		var courseVM = new CourseVM
		{
			Name = course.Name,
			Description = course.Description,
			Category = course.Category,
			StartDate = course.StartDate,
			EndDate = course.EndDate
		};

		return View("Details", courseVM);
	}


}
