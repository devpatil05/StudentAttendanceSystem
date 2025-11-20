using System;
using System.Collections.Generic;
using StudentAttendance.Models;

namespace StudentAttendance.Services
{
    public interface IAttendanceService
    {
        IEnumerable<Attendance> GetAll();
        IEnumerable<Attendance> GetByStudentId(int studentId);
        IEnumerable<Attendance> GetByDate(DateTime date);
        Attendance Create(Attendance a);
        bool Delete(int id);
    }
}
