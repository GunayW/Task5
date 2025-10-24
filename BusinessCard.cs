using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task5;

internal class BusinessCard : Card
{
    public BusinessCard(string cardNumber, string ownerName, double balance, double annualFee) : base(cardNumber, ownerName, balance, annualFee)
    {
    }
    public override void Withdraw(double amount)
    {
        if (amount < 0)
        {

            Console.WriteLine($"cannot be negative");
        }
        else if (amount + 2 > Balance)
        {
            Console.WriteLine("Insufficient balance");
        }
        else
        {
            Balance -= (amount + 2);
            double cashback = amount * 5 / 100;
            Balance += cashback;
            Console.WriteLine($"Balance: {Balance}");
        }
    }
}
