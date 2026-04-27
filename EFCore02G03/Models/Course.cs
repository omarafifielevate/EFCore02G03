using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore02G03.Models
{
    internal class Course
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public ICollection<TakenCourses>? Employees { get; set; }
        
    }
}
