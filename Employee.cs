using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_LINQ_Queries_Employee_Department_Collections
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public string Department {  get; set; }

        public decimal Salary {  get; set; }

        public int DepartmentId {  get; set; }
    }
}
