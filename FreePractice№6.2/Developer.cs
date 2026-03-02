class Developer : Employee
{
    double HourlyRate { get; set; }
    int HoursWorked { get; set; }

    public override double CalculateSalary()
    {
        return HourlyRate * HoursWorked;
    }
    public Developer(double _HourlyRate, int _HoursWorked)
    {
        HourlyRate = _HourlyRate;
        HoursWorked = _HoursWorked;
    }
}