public class SmartRoom : IRoom
{
    List<IDevice> idevice = new List<IDevice>();
    public void AddDevice(IDevice device)
    {
        this.idevice.Add(device);
    }
    public void AddDevice(params IDevice[] dev)
    {
        foreach (var device in dev)
        {
            this.AddDevice(device);
        }
    }
    public void TurnAllLightsOn()
    {
        foreach (var item in idevice)
        {
            if (item is Lamp lamp)
            {
                lamp.TurnOn();
            }
        }
    }
}