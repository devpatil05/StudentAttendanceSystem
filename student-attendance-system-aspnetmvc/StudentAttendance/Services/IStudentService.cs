using System.Collections.Generic;
using StudentAttendance.Models;

namespace StudentAttendance.Services
{
    public interface IStudentService
    {
        IEnumerable<Student> GetAll();
        Student? GetById(int id);
        Student Create(Student s);
        bool Update(Student s);
        bool Delete(int id);
    }
}
