
using System;

namespace ECommercePaymentSystem
{
    public class PayPalProcessor : PaymentProcessor
    {
        public PayPalProcessor(decimal amount)
            : base(amount)
        {
        }
        public override void ProcessPayment()
        {
            Console.WriteLine("PayPal Payment");
            Console.WriteLine("Checking PayPal account...");
            Console.WriteLine("Verifying login credentials...");
            Console.WriteLine("PayPal account verified!");
            Console.WriteLine("PayPal Payment Successful!");
        }
    }
}
