using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeePayrollSystem
{
    public class FullTimeEmployee : Employee
    {
        public decimal MonthlySalary { get; set; }
        public FullTimeEmployee(string name, int employeeID, decimal monthlySalary) : base(name, employeeID)
        {
            MonthlySalary = monthlySalary;
        }
        public override decimal CalculateSalary()
        {
            return MonthlySalary;
        }
        
    }
}
