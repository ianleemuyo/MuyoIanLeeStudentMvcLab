using System.ComponentModel.DataAnnotations;

namespace StudentMvcLab.Models;

public class Department
{
    public int Id { get; set; }
    [Required] public string Name { get; set; } = "";
    public List<Course> Courses { get; set; } = new();
}
