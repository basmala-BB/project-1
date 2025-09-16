using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project_1.Models
{
    public class Course
    {
        public int CourseId { get; set; }
        [MaxLength(80)]
        [Unicode(true)]
        public string Name { get; set; }
        [Unicode(true)]
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public List<Resource> Resources { get; set; }
        public List<StudentCourse> StudentCourses { get; set; }
        public List<Homework> homeworks { get; set; }

    }
}
