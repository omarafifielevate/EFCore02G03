using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore02G03.Models
{
    internal class Employee
    {
        //Primary Key => Id || EployeeId
        //[Key]
        public int Id { get; set; }

        //Not Nullable => Varchar(Max)
        //[Required(ErrorMessage = "Name Was Not Provided")]
        public string Name { get; set; }


        //OWNed Property
        //public string HomeStreet { get; set; }
        //public string HomeCity { get; set; }
        //public string HomeCountry { get; set; }
        //public string ShippingStreet { get; set; }
        //public string ShippingCity { get; set; }
        //public string ShippingCountry { get; set; }


        public Address HomeAddress { get; set; }





        //Nullable => varchar(max)
        //[MaxLength(100, ErrorMessage = "The Length Must Not Exceed 100 letters")]
        //[Required()]
        //public string? Address { get; set; }

        //decimal(18, 2)
        public decimal Salary { get; set; }

        public DateTime CreatedAt { get; set; }// = DateTime.Now;

        //public Car Car { get; set; }

        public Employee Manager { get; set; }
        public int? ManagerId { get; set; }

        public ICollection<Employee> EmployeesISupervise { get; set; }

        public EmpCar? EmployeesCar { get; set; }


        public int DepartmentId { get; set; }
        public Department Department { get; set; }


        public ICollection<TakenCourses>? Courses { get; set; }

        //[NotMapped]
        //public int Ay7aga { get; set; }

    }
}
