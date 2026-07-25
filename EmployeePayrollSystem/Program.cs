namespace EmployeePayrollSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Employee> employees = new List<Employee>
            {
                new FullTimeEmployee("Aysel", 1, 5000),
                new PartTimeEmployee("Aydin", 2, 20, 80),
                new Contractor("Gunay", 3, 3000)
            };

            foreach(Employee employee in employees) 
            {
                employee.DisplayEmployeeInfo();
            }
        }
    }
}
