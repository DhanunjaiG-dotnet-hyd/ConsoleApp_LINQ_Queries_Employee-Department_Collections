using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_LINQ_Queries_Employee_Department_Collections
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Employee> employees = new List<Employee>
        {
            new Employee { Id = 1, Name = "John", Department = "IT", Salary = 60000, DepartmentId = 1 },
            new Employee { Id = 2, Name = "Sarah", Department = "HR", Salary = 50000, DepartmentId = 2 },
            new Employee { Id = 3, Name = "Steve", Department = "IT", Salary = 70000, DepartmentId = 1 },
            new Employee { Id = 4, Name = "Anna", Department = "Finance", Salary = 80000, DepartmentId = 3 },
            new Employee { Id = 5, Name = "Mike", Department = "Finance", Salary = 65000, DepartmentId = 3 },
            new Employee { Id = 6, Name = "John", Department = "IT", Salary = 60000, DepartmentId = 1 } // Duplicate name
        };

            List<Department> departments = new List<Department>
        {
            new Department { DepartmentId = 1, DepartmentName = "IT" },
            new Department { DepartmentId = 2, DepartmentName = "HR" },
            new Department { DepartmentId = 3, DepartmentName = "Finance" }
        };

            //Filtered Data
            var FilteredData = employees.Where(e => e.Salary > 60000);
            Console.WriteLine("1.Employees with salary > 60000");
            foreach(var emp in FilteredData)
            {
                Console.WriteLine(emp.Name+" - "+emp.Salary);
            }

            //Selected Data
            var selectedData = employees.Select(e =>new  {e.Name, e.Salary });
            Console.WriteLine("\n2.Select Employees with only Name and Salary");
            foreach (var emp in selectedData)
            {
                Console.WriteLine(emp.Name + " - " + emp.Salary);
            }

            //Sorted Data

            Console.WriteLine("\n3.1 Employees Sorted by Name in Ascending");
            var AsecSort = employees.OrderBy(e => e.Name);
            foreach (var emp in AsecSort)
            {
                Console.WriteLine(emp.Name + " - " + emp.Salary);
            }


            Console.WriteLine("\n3.2 Employees Sorted by Salary in descending");
            var DescSort = employees.OrderByDescending(e => e.Salary);
            foreach (var emp in DescSort)
            {
                Console.WriteLine(emp.Name + " - " + emp.Salary);
            }

            Console.WriteLine("\n4.Grouped By Department:");

            var GroupData = employees.Where(e=>e.Id!=0).GroupBy(e => e.Department);

            foreach (var group in GroupData)
            {
                Console.WriteLine($"\n{group.Key} Department:   ");

                foreach (var emp in group)
                {
                    Console.WriteLine("- "+emp.Name);
                }
            }


            Console.WriteLine("\n5.Joined Data(Employee + Department)");

            var innerJoin = employees.Join(departments, emp => emp.DepartmentId, dept => dept.DepartmentId, (emp, dept) => new { empName = emp.Name, deptName = dept.DepartmentName });
            foreach (var row in innerJoin)
            {
                Console.WriteLine(row.empName + " - " + row.deptName);
            }

            Console.WriteLine("\n6.Distinct Employee Names: ");
            var distinctSelectResult = employees.Select(emp => emp.Name).Distinct();
            foreach (var row in distinctSelectResult)
            {
                Console.WriteLine(row);
            }

            Console.WriteLine("\n7.Pagination (Skip Take) - Names");
            var secondPageResults = distinctSelectResult.Skip(2).Take(2);
            foreach (var row in secondPageResults)
            {
                Console.WriteLine(row);
            }

        }
    }
}
