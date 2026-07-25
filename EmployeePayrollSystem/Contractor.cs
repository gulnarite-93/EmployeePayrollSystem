using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeePayrollSystem
{
    public class Contractor : Employee
    {
        public decimal ProjectPayment { get; set; }
        public Contractor(string name, int employeeID, decimal projectPayment) : base(name, employeeID)
        {
            ProjectPayment = projectPayment;
        }
        public override decimal CalculateSalary()
        {
            return ProjectPayment;
        }
    }
}
