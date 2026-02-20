using Microsoft.AspNetCore.Mvc;
using StudentManaementWebApplication.Services;

namespace StudentManaementWebApplication.Controllers
{
    public class StudentController : Controller
    {
        private readonly IStudentService _studentService;

        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }
        //displaying the student records
        public IActionResult MyRecord()
        {
            string username = HttpContext.Session.GetString("username");

            var students = _studentService.GetAllStudents();
            var student = students.FirstOrDefault(s => s.username == username);

            return View(student);
        }
    }
}