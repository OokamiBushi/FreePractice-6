public class AirConditioner : IDevice
{
    public bool IsOn { get; set; }
    public void TurnOn()
    {
        Console.WriteLine("Кондиционер включен");
        IsOn = true;
    }
}