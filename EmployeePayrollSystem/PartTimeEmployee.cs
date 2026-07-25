using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeePayrollSystem
{
    public class PartTimeEmployee : Employee
    {
        public decimal HourlyRate { get; set; }
        public int HoursWorked { get; set; }
        public PartTimeEmployee(string name, int employeeID, decimal hourlyRate, int hoursWorked) : base(name, employeeID)
        {
            HourlyRate = hourlyRate;
            HoursWorked = hoursWorked;
        }
        public override decimal CalculateSalary()
        {
            return HourlyRate * HoursWorked;
        }
    }
}
