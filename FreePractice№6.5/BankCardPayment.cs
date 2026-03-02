class BankCardPayment : PaymentSystem, IPaymentProcessor
{
    public void ProcessPayment(decimal amount)
    {
        Console.WriteLine($"Оплата картой {SystemName} на сумму {amount}");
    }
    public override void ShowInfo()
    {
        Console.WriteLine($"Имя системы: {SystemName}");
    }
    public BankCardPayment(string systemName)
    {
        SystemName = systemName;
    }
}