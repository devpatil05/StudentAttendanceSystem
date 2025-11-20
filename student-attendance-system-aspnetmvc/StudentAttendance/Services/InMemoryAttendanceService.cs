using System;
using System.Collections.Generic;
using System.Linq;
using StudentAttendance.Models;

namespace StudentAttendance.Services
{
    public class InMemoryAttendanceService : IAttendanceService
    {
        private readonly List<Attendance> _attendances = new();
        private int _nextId = 1;

        public IEnumerable<Attendance> GetAll() => _attendances;

        public IEnumerable<Attendance> GetByDate(DateTime date) => _attendances.Where(a => a.Date.Date == date.Date);

        public IEnumerable<Attendance> GetByStudentId(int studentId) => _attendances.Where(a => a.StudentId == studentId);

        public Attendance Create(Attendance a)
        {
            a.Id = _nextId++;
            _attendances.Add(a);
            return a;
        }

        public bool Delete(int id)
        {
            var a = _attendances.FirstOrDefault(x => x.Id == id);
            if (a == null) return false;
            _attendances.Remove(a);
            return true;
        }
    }
}
