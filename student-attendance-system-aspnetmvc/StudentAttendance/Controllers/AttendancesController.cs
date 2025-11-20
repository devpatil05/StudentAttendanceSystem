using Microsoft.AspNetCore.Mvc;
using StudentAttendance.Models;
using StudentAttendance.Services;
using System;

namespace StudentAttendance.Controllers
{
    public class AttendancesController : Controller
    {
        private readonly IAttendanceService _attendanceService;
        private readonly IStudentService _studentService;

        public AttendancesController(IAttendanceService attendanceService, IStudentService studentService)
        {
            _attendanceService = attendanceService;
            _student_service = studentService;
        }

        public IActionResult Index(DateTime? date)
        {
            var d = date ?? DateTime.Today;
            var attendances = _attendanceService.GetByDate(d);
            ViewBag.Date = d;
            ViewBag.Students = _studentService.GetAll();
            return View(attendances);
        }

        public IActionResult Create(DateTime? date)
        {
            ViewBag.Students = _studentService.GetAll();
            var model = new Attendance { Date = date ?? DateTime.Today };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Attendance a)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Students = _studentService.GetAll();
                return View(a);
            }
            _attendanceService.Create(a);
            return RedirectToAction(nameof(Index), new { date = a.Date.ToString("yyyy-MM-dd") });
        }

        public IActionResult Delete(int id)
        {
            var item = _attendanceService.GetAll().FirstOrDefault(x => x.Id == id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _attendanceService.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
