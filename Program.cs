
using System;
using System.Collections.Generic;

namespace ECommercePaymentSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==================================");
            Console.WriteLine("  E-COMMERCE PAYMENT SYSTEM");
            Console.WriteLine("==================================");

            List<PaymentProcessor> payments =
                new List<PaymentProcessor>();

            payments.Add(new CreditCardProcessor(2500));
            payments.Add(new PayPalProcessor(1500));

            foreach (PaymentProcessor payment in payments)
            {
                Console.WriteLine("\n----------------------------------");

                payment.ProcessPayment();

                payment.PrintReceipt();
            }

            Console.WriteLine("\n==================================");
            Console.WriteLine("All Payments Processed!");
            Console.WriteLine("==================================");

            Console.ReadLine();
        }
    }
}
