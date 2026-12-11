using ECommercePaymentProcessingSystem;

List<PaymentProcessor> payments = new List<PaymentProcessor>
{
    new CreditCardProcessor(1500.00m),
    new PayPalProcessor(2500.00m)
};

foreach (PaymentProcessor payment in payments)
{
    payment.ProcessPayment();
    payment.PrintReceipt();
    Console.WriteLine("--------------------------------");
}
