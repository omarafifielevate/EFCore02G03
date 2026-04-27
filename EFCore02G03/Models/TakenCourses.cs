using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore02G03.Models
{
    internal class TakenCourses
    {

        public Course Course { get; set; }
        public int CourseId { get; set; }


        public Employee Employee { get; set; }
        public int EmployeeId { get; set; }

        public int Grade { get; set; }



    }
}
