using Microsoft.AspNetCore.Mvc;
using StudentAttendance.Models;
using StudentAttendance.Services;

namespace StudentAttendance.Controllers
{
    public class StudentsController : Controller
    {
        private readonly IStudentService _studentService;
        private readonly IAttendanceService _attendanceService;

        public StudentsController(IStudentService studentService, IAttendanceService attendanceService)
        {
            _studentService = studentService;
            _attendanceService = attendanceService;
        }

        public IActionResult Index()
        {
            var students = _studentService.GetAll();
            return View(students);
        }

        public IActionResult Details(int id)
        {
            var s = _studentService.GetById(id);
            if (s == null) return NotFound();
            var attendances = _attendance_service.GetByStudentId(id);
            ViewBag.Attendances = attendances;
            return View(s);
        }

        public IActionResult Create() => View(new Student());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Student s)
        {
            if (!ModelState.IsValid) return View(s);
            _studentService.Create(s);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var s = _studentService.GetById(id);
            if (s == null) return NotFound();
            return View(s);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Student s)
        {
            if (!ModelState.IsValid) return View(s);
            _studentService.Update(s);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var s = _studentService.GetById(id);
            if (s == null) return NotFound();
            return View(s);
        }

        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _studentService.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
