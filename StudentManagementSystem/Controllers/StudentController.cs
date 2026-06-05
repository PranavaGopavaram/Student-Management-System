using Microsoft.AspNetCore.Mvc;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Controllers
{
    public class StudentController : Controller
    {
        private List<Student> GetStudents()
        {
            return new List<Student>
            {
                new Student { Id = 1, Name = "Pranava", Age = 21, Course = "Computer Engineering" },
                new Student { Id = 2, Name = "Rahul", Age = 22, Course = "Mechanical" },
                new Student { Id = 3, Name = "Priya", Age = 20, Course = "ECE" }
            };
        }

        public IActionResult Index()
        {
            var students = GetStudents();
            return View(students);
        }

        public IActionResult Details(int id)
        {
            var students = GetStudents();
            var student = students.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                return NotFound();
            }

            return View(student);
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
