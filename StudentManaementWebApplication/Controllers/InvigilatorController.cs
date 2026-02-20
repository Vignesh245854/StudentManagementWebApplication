using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using StudentManaementWebApplication.Models;
using StudentManaementWebApplication.Services;

namespace StudentManaementWebApplication.Controllers
{
    public class InvigilatorController : Controller
    {
        private readonly IStudentService _studentService;

        public InvigilatorController(IStudentService studentService)
        {
            _studentService = studentService;
        }
        //dshboard actions
        public IActionResult Dashboard()
        {
            if (HttpContext.Session.GetString("role") != "Invigilator")
                return RedirectToAction("Login", "Account");

            return View();
        }
        //displaying student  get al
        public IActionResult DisplayStudents()
        {
            var students = _studentService.GetAllStudents();
            return View(students);
        }

        public IActionResult Search(int? rollNo)
        {
            if (rollNo == null)
                return View();

            var student = _studentService.GetStudentByRollNo(rollNo.Value);
            return View(student);
        }

        public IActionResult Create()
        {
            return View();
        }
        //entering students details in the 
        [HttpPost]
        public IActionResult Create(Student student, string StudentPassword)
        {
            if (!ModelState.IsValid)
            {
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    Console.WriteLine(error.ErrorMessage);
                }

                return View(student);
            }

            _studentService.CreateStudent(student, StudentPassword);

            return RedirectToAction("DisplayStudents");
        }
        //update marks alerts and controller
        [HttpPost]
        public IActionResult UpdateMarks(Student student)
        {
            _studentService.UpdateStudentMarks(student);

            TempData["SuccessMessage"] = "Marks updated successfully!";
            return RedirectToAction("Search", new { rollNo = student.RollnNumber });
        }
        //disabe the student
        [HttpPost]
        public IActionResult Disable(int rollNo)
        {
            _studentService.UpdateStudentStatus(rollNo, false);

            TempData["SuccessMessage"] = "Student disabled successfully!";
            return RedirectToAction("Search", new { rollNo = rollNo });
        }
        //used to enable the disabledstudents
        [HttpPost]
        public IActionResult Enable(int rollNo)
        {
            _studentService.UpdateStudentStatus(rollNo, true);

            TempData["SuccessMessage"] = "Student enabled successfully!";
            return RedirectToAction("Search", new { rollNo = rollNo });
        }
    }
}