namespace ECommercePaymentProcessingSystem;

public abstract class PaymentProcessor
{
    protected decimal Amount { get; set; }

    protected PaymentProcessor(decimal amount)
    {
        Amount = amount;
    }

    public abstract void ProcessPayment();

    public void PrintReceipt()
    {
        Console.WriteLine($"Payment receipt: Amount paid = {Amount:C}");
    }
}
