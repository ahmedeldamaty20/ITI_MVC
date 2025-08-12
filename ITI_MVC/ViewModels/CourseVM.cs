using ITI_MVC.Models;

namespace ITI_MVC.ViewModels;
public class CourseVM
{
	public string Name { get; set; } = string.Empty;
	public string Description { get; set; } = string.Empty;
	public Category Category { get; set; } 
	public DateTime StartDate { get; set; } 
	public DateTime EndDate { get; set; } 
	public Guid InstructorId { get; set; }
}