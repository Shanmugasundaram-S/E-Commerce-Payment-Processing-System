namespace ECommercePaymentProcessingSystem;

public class CreditCardProcessor : PaymentProcessor
{
    public CreditCardProcessor(decimal amount) : base(amount)
    {
    }

    public override void ProcessPayment()
    {
        Console.WriteLine("Validating credit card details...");
        Console.WriteLine("Credit card authorization successful.");
    }
}
