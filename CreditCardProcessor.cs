
using System;

namespace ECommercePaymentSystem
{
    public class CreditCardProcessor : PaymentProcessor
    {
        public CreditCardProcessor(decimal amount)
            : base(amount)
        {
        }

        public override void ProcessPayment()
        {
            Console.WriteLine("Credit Card Payment");
            Console.WriteLine("Validating card details...");
            Console.WriteLine("Connecting to bank...");
            Console.WriteLine("Card authorization successful!");
            Console.WriteLine("Credit Card Payment Successful!");
        }
    }
}
