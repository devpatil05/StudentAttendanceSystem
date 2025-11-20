using System;
using System.ComponentModel.DataAnnotations;

namespace StudentAttendance.Models
{
    public class Attendance
    {
        public int Id { get; set; }

        [Required]
        public int StudentId { get; set; }

        [DataType(DataType.Date)]
        public DateTime Date { get; set; } = DateTime.Today;

        public bool IsPresent { get; set; }
    }
}
