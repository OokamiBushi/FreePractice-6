class Car : Vehicle
{
    public override void Move()
    {
        Console.WriteLine($"Машина едет со скоростью {Speed} км/ч");
    }
    public Car(int speed)
    {
        Speed = speed;
    }
}