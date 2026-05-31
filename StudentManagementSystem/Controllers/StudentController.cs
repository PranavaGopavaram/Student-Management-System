using Microsoft.AspNetCore.Mvc;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult Index()
        {
            var students = new List<Student>
            {
                new Student
                {
                    Id = 1,
                    Name = "Pranava",
                    Age = 21,
                    Course = "Computer Engineering"
                },
                new Student
                {
                    Id = 2,
                    Name = "Rahul",
                    Age = 22,
                    Course = "Mechanical"
                },
                new Student
                {
                    Id = 3,
                    Name = "Priya",
                    Age = 20,
                    Course = "ECE"
                }
            };

            return View(students);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Student student)
        {
            Console.WriteLine(student.Name);

            return RedirectToAction("Index");
        }
    }
}
