
using System;

namespace ECommercePaymentSystem
{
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
            Console.WriteLine("Payment Receipt");
            Console.WriteLine($"Payment Amount: Rs. {Amount:F2}");
            Console.WriteLine("Thank you for shopping!");
        }
    }
}
