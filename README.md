<<<<<<< HEAD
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
=======
# Module 1 – C# Fundamentals and OOPS

## Project: E-Commerce Payment Processing System

### Description
This project demonstrates Object-Oriented Programming concepts in C# through an E-Commerce Payment Processing System.

### Concepts Covered
- Abstract Classes
- Inheritance
- Method Overriding
- Encapsulation
- Dynamic Polymorphism

### Payment Methods
1. Credit Card Payment
2. PayPal Payment

### Technologies Used
- C#
- .NET
- Visual Studio

### Objective
To implement multiple payment methods using abstraction, inheritance, and runtime polymorphism.
>>>>>>> 314282fdf41d8745529ecfb42ef2cb5a54e757ef
