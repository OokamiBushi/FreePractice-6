public class Lamp : IDevice
{
    public bool IsOn { get; set; }
    public void TurnOn()
    {
        Console.WriteLine("Лампа включена");
        IsOn = true;
    }
}