class DigitalWalletPayment : PaymentSystem, IPaymentProcessor
{
    public override void ShowInfo()
    {
        Console.WriteLine($"Имя системы: {SystemName}");
    }
    public void ProcessPayment(decimal amount)
    {
        Console.WriteLine($"Оплата кошельком {SystemName} на сумму {amount}");
    }
    public DigitalWalletPayment(string systemName)
    {
        SystemName = systemName;
    }
}