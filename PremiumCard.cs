using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task5;

internal class PremiumCard : Card
{
    public PremiumCard(string cardNumber, string ownerName, double balance, double annualFee)
        : base(cardNumber, ownerName, balance, annualFee)
    {
    }
    public override void Withdraw(double amount)
    {
        if (amount <0)
        {
           
            Console.WriteLine($"cannot be negative");
        }
        else if (amount > Balance)
        {
            Console.WriteLine("Insufficient balance");
        }
        else
        {
            Balance -= amount;
            double cashback = amount * 3 / 100;
            Balance += cashback;
            Console.WriteLine($"Balance: { Balance }");
//ayliq xercleme limiti elave ede bilmedim
        }
    }
}
