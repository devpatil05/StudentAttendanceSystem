using System.Collections.Generic;
using System.Linq;
using StudentAttendance.Models;

namespace StudentAttendance.Services
{
    public class InMemoryStudentService : IStudentService
    {
        private readonly List<Student> _students = new();
        private int _nextId = 1;

        public InMemoryStudentService()
        {
            Create(new Student { Name = "Riya Patel", Email = "riya@example.com", Class = "BSc-1" });
            Create(new Student { Name = "Karan Mehta", Email = "karan@example.com", Class = "BSc-1" });
        }

        public Student Create(Student s)
        {
            s.Id = _nextId++;
            _students.Add(s);
            return s;
        }

        public bool Delete(int id)
        {
            var s = _students.FirstOrDefault(x => x.Id == id);
            if (s == null) return false;
            _students.Remove(s);
            return true;
        }

        public IEnumerable<Student> GetAll() => _students;

        public Student? GetById(int id) => _students.FirstOrDefault(x => x.Id == id);

        public bool Update(Student s)
        {
            var existing = _students.FirstOrDefault(x => x.Id == s.Id);
            if (existing == null) return false;
            existing.Name = s.Name;
            existing.Email = s.Email;
            existing.Class = s.Class;
            return true;
        }
    }
}
