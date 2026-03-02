class UniversalEmployee : ICook, IDeliverer
{
    public void Work()
    {
        Console.WriteLine("Универсальный-работник");
    }
    public void DeliverOrder()
    {
        Console.WriteLine("Доставляет заказ.");
    }
    public void CookFood()
    {
        Console.WriteLine("Готовит еду.");
    }
}