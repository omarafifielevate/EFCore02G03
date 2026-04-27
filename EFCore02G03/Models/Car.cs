using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore02G03.Models
{
    internal class Car
    {
        public int Id { get; set; }
        public string Madel { get; set; }


        public EmpCar? CarsEployee { get; set; }

        //public Employee Employee { get; set; }


        ////[InverseProperty(nameof(Employee.EmpId))]
        //public int EmployeeId { get; set; }

    }
}
