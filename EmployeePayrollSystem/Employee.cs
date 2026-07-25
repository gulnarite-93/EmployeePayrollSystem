using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeePayrollSystem
{
    public abstract class Employee
    {
        public string Name { get; set; }
        public int EmployeeID { get; set; }
        public Employee(string name, int employeeID)
        {
            Name = name;
            EmployeeID = employeeID;
        }
        public abstract decimal CalculateSalary();
        public virtual void DisplayEmployeeInfo()
        {
            Console.WriteLine($"Employee Name: {Name}");
            Console.WriteLine($"Employee ID: {EmployeeID}");
            Console.WriteLine($"Employee Salary: {CalculateSalary()}");
        }
    }
}
