using StudentMvcLab.Models;

namespace StudentMvcLab.Data;

public static class SeedData
{
    public static void Run(ApplicationDbContext db)
    {
        if (db.Departments.Any() || db.Students.Any()) return;

        var it = new Department { Name = "Information Technology" };
        var cs = new Department { Name = "Computer Science" };
        var ins = new Department { Name = "Information Systems" };
        // No courses: use this one to test a successful delete
        db.Departments.AddRange(it, cs, ins, new Department { Name = "Multimedia Arts" });

        var c = new[]
        {
            new Course { Title = "Object-Oriented Programming", Department = cs },
            new Course { Title = "Data Structures and Algorithms", Department = cs },
            new Course { Title = "Database Management Systems", Department = ins },
            new Course { Title = "Web Development", Department = it },
            new Course { Title = "Computer Networks", Department = it },
            new Course { Title = "Software Engineering", Department = ins }
        };
        var s = new[] { "Ana Reyes", "Ben Santos", "Carla Cruz", "Diego Ramos", "Ella Garcia" }
            .Select(n => new Student { Name = n, Age = 20, Course = "BSCS" }).ToArray();
        db.Courses.AddRange(c);
        db.Students.AddRange(s);

        // Ella has no enrollments, to test the empty message
        int[][] picks = { new[] { 0, 1, 3 }, new[] { 2, 3, 5 }, new[] { 0, 4 }, new[] { 1, 2 } };
        for (var i = 0; i < picks.Length; i++)
            foreach (var j in picks[i])
                db.Enrollments.Add(new Enrollment { Student = s[i], Course = c[j] });

        db.SaveChanges();
    }
}
