using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore02G03.Models
{
    internal class EmpCar
    {



        public Car Car { get; set; }
        public int CarId { get; set; }


        public Employee Employee { get; set; }
        public int EmployeeId { get; set; }


    }
}
