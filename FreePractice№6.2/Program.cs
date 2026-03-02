List<Employee> employees = new List<Employee> { new Manager(3000), new Developer(1000, 8) };
foreach (var emp in employees)
{
    Console.WriteLine(emp.CalculateSalary());
}