class Manager : Employee
{
    public double BaseSalary { get; set; }

    public override double CalculateSalary()
    {
        return BaseSalary + 1000;
    }
    public Manager(double _BaseSalary)
    {
        BaseSalary = _BaseSalary;
    }

}