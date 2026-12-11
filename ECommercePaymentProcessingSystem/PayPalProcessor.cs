namespace ECommercePaymentProcessingSystem;

public class PayPalProcessor : PaymentProcessor
{
    public PayPalProcessor(decimal amount) : base(amount)
    {
    }

    public override void ProcessPayment()
    {
        Console.WriteLine("Checking PayPal login...");
        Console.WriteLine("PayPal payment completed successfully.");
    }
}
