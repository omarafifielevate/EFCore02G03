using EFCore02G03.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using System.Threading.Tasks;

namespace EFCore02G03;

internal class Program
{
    static async Task Main(string[] args)
    {
        using AppDbContext appContext = new();

        #region Shadow Property


        //var emp = await appContext.Employees.FirstOrDefaultAsync();

        //if (emp != null)
        //{

        //    var empCreationDate = appContext.Entry(emp).Property("CreationDate").CurrentValue;
        //    Console.WriteLine(empCreationDate);

        //    appContext.Entry(emp).Property("CreationDate").CurrentValue = DateTime.Now;

        //    await appContext.SaveChangesAsync();

        //}


        #endregion

        #region CRUD Operations

        #region Create

        //var employee = new Employee()
        //{
        //    Name = "Hossam",
        //    Salary = 30000,
        //    DepartmentId = 1,
        //    ManagerId = 3,
        //    HomeAddress = new Address()
        //    {
        //        City = "Cairo",
        //        Street = "Nasr-Road",
        //        Country = "EGY"
        //    }
        //};
        //Console.WriteLine(appContext.Entry(employee).State); //Detached

        ////appContext.Entry(employee).State = EntityState.Added;
        ////appContext.Add(employee);
        //appContext.Employees.Add(employee); //Added
        ////appContext.Set<Employee>().Add(employee);
        //Console.WriteLine(appContext.Entry(employee).State); //Added

        //await appContext.SaveChangesAsync();
        //Console.WriteLine(appContext.Entry(employee).State); //UnChaged


        ////await appContext.SaveChangesAsync();



        #endregion

        #region Read


        ////var emps = appContext.Employees.AsNoTracking().ToList();

        ////Console.WriteLine(appContext.Entry(emps[0]).State); //Detached

        ////emps[0].Name = "Ziad";
        ////Console.WriteLine(appContext.Entry(emps[0]).State); //Detached

        ////await appContext.SaveChangesAsync();

        //var emp02 = appContext.Employees.Find(3);

        //var emp01 = appContext.Employees.FirstOrDefault(e => e.Id == 3);






        #endregion

        #region Update

        //var emp = appContext.Employees.FirstOrDefault();
        //Console.WriteLine(appContext.Entry(emp).State); // Unchanged

        //emp.Salary += 1000;

        //appContext.Update(emp);
        ////appContext.Entry(emp).State = EntityState.Modified;
        ////appContext.Set<Employee>().Update(emp);
        ////appContext.Employees.Update(emp);

        //Console.WriteLine(appContext.Entry(emp).State); // Modified


        //await appContext.SaveChangesAsync();
        //Console.WriteLine(appContext.Entry(emp).State); // Unchanged


        #endregion

        #region Delete

        //var emp = appContext.Employees.FirstOrDefault(e => e.Salary > 24000); // Unchanged
        //Console.WriteLine(appContext.Entry(emp).State);


        //appContext.Entry(emp).State = EntityState.Deleted;
        //Console.WriteLine(appContext.Entry(emp).State);




        //await appContext.SaveChangesAsync();
        //Console.WriteLine(appContext.Entry(emp).State);


        #endregion

        #region Bulk Operations

        //var emps = appContext.Employees.ToList();
        //foreach ( var employee in emps)
        //{
        //    employee.Salary += 1000;
        //}
        //await appContext.SaveChangesAsync();


        //await appContext.Employees.ExecuteUpdateAsync(e => e.SetProperty(e => e.Salary, e => e.Salary + 500)
        //                                                    .SetProperty(e => e.Name, e => e.Name + "Updated"));



        #endregion

        #region Update UnConnected
        
        var employee = new Employee()
        {
            Id = 6,
            Name = "Hossam"
        };

        //Method 01
        //appContext.Employees.Update(employee);

        //Method 02
        appContext.Attach(employee);
        appContext.Entry(employee).Property(e => e.Name).IsModified = true;


        await appContext.SaveChangesAsync();

        #endregion


        #endregion





    }
}
