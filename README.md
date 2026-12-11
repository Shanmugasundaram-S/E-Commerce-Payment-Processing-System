# E-Commerce Payment Processing System

## Module 1 – C# Fundamentals and OOPS

### Description
A console-based C# application that demonstrates how an e-commerce checkout system can process different payment methods through a common base type.

### Requirements implemented
- Abstract class `PaymentProcessor`
- Protected `Amount` property
- Abstract `ProcessPayment()` method
- Concrete `PrintReceipt()` method
- Derived classes `CreditCardProcessor` and `PayPalProcessor`
- Dynamic polymorphism using a `List<PaymentProcessor>`

### Project structure
```text
E-Commerce-Payment-Processing-System/
├── README.md
└── ECommercePaymentProcessingSystem/
    ├── ECommercePaymentProcessingSystem.csproj
    ├── PaymentProcessor.cs
    ├── CreditCardProcessor.cs
    ├── PayPalProcessor.cs
    └── Program.cs
```

### Run the project
1. Open `ECommercePaymentProcessingSystem.csproj` in Visual Studio.
2. Build the project.
3. Run the application with **Ctrl + F5**.

### Expected output
```text
Validating credit card details...
Credit card authorization successful.
Payment receipt: Amount paid = ₹1,500.00
--------------------------------
Checking PayPal login...
PayPal payment completed successfully.
Payment receipt: Amount paid = ₹2,500.00
--------------------------------
```

The currency symbol in the receipt depends on the computer's regional settings.
