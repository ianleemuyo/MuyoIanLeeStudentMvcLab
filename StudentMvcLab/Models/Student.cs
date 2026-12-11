using System.ComponentModel.DataAnnotations;

namespace StudentMvcLab.Models;

public class Student
{
    public int Id { get; set; }
    [Required] public string Name { get; set; } = "";
    [Range(15, 100)] public int Age { get; set; }
    [Required] public string Course { get; set; } = "";
    public List<Enrollment> Enrollments { get; set; } = new();
}
