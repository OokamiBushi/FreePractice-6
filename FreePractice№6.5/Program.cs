PaymentSystem[] paymentSystem = new PaymentSystem[] { new DigitalWalletPayment("Kiwi"), new BankCardPayment("Alfa") };
IPaymentProcessor[] iPaymentProcessor = new IPaymentProcessor[] { new DigitalWalletPayment("Kiwi"), new BankCardPayment("Alfa") };
for (int i = 0; i < paymentSystem.Length; i++)
{
    paymentSystem[i].ShowInfo();
}
for (int i = 0; i < iPaymentProcessor.Length; i++)
{
    Random rnd = new Random();
    iPaymentProcessor[i].ProcessPayment((decimal)(rnd.NextDouble() * (10000 - 1) + 1));
}