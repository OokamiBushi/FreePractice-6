class Courier : IDeliverer
{
    public void Work()
    {
        Console.WriteLine("Курьер");
    }
    public void DeliverOrder()
    {
        Console.WriteLine("Доставляет заказ.");
    }
}