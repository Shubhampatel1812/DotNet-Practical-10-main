using Microsoft.AspNetCore.Mvc;
using Practical10_StudentAPI.Models;

namespace Practical10_StudentAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        // In-memory sample data. Data resets when the application restarts.
        private static readonly List<Student> students = new()
        {
            new Student
            {
                Id = 1,
                Name = "KIRTAN CHAUHAN",
                Email = "kirtan9972@gmail.com",
                Course = "Computer Engineering",
                Semester = 5
            },
            new Student
            {
                Id = 2,
                Name = "Ridham Patel",
                Email = "ridham@gmail.com",
                Course = "Computer Engineering",
                Semester = 5
            },
            new Student
            {
                Id = 3,
                Name = "Preet Vora",
                Email = "preet@gmail.com",
                Course = "Computer Engineering",
                Semester = 5
            }
        };

        // GET: api/students
        [HttpGet]
        public IActionResult GetStudents()
        {
            return Ok(students);
        }

        // GET: api/students/1
        [HttpGet("{id}")]
        public IActionResult GetStudent(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);

            if (student == null)
                return NotFound();

            return Ok(student);
        }

        // POST: api/students
        [HttpPost]
        public IActionResult AddStudent(Student student)
        {
            student.Id = students.Count == 0 ? 1 : students.Max(s => s.Id) + 1;
            students.Add(student);

            return Ok(student);
        }

        // PUT: api/students/1
        [HttpPut("{id}")]
        public IActionResult UpdateStudent(int id, Student updatedStudent)
        {
            var student = students.FirstOrDefault(s => s.Id == id);

            if (student == null)
                return NotFound();

            student.Name = updatedStudent.Name;
            student.Email = updatedStudent.Email;
            student.Course = updatedStudent.Course;
            student.Semester = updatedStudent.Semester;

            return Ok(student);
        }

        // DELETE: api/students/1
        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);

            if (student == null)
                return NotFound();

            students.Remove(student);

            return Ok("Student deleted successfully");
        }
    }
}
