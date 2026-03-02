List<IWorker> workers = new List<IWorker> { new PizzaChef(), new Courier(), new UniversalEmployee() };

foreach (var item in workers)
{
    item.Work();
    if (item is ICook iCook)
    {
        iCook.CookFood();
    }
    if (item is IDeliverer iDeliverer)
    {
        iDeliverer.DeliverOrder();
    }
}