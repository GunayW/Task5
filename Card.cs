using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task5;

internal class Card
{
    private string _cardNumber;
    private string _ownerName;
    private double _balance;
    private double _annualFee;


    public Card(string cardNumber,string ownerName,double balance,double annualFee)
    {
        _cardNumber = cardNumber;
        _ownerName = ownerName;
        _balance = balance;
        _annualFee = annualFee;
    }
    public string CardNumber 
    { get{ return _cardNumber; } }
    public string OwnerName { get { return _ownerName; } set { _ownerName = value; } }
    public double Balance
    {
        get { return _balance; }
        set
        {
            if (value >= 0)
            {
                _balance = value;
            }
            else
            {
                Console.WriteLine($"Balans menfi ola bilmez");
            }
        }
    }
    public double AnnualFee
    { get { return _annualFee; } 
        set
        {
            if (value>=0)
            {
                _annualFee = value;
            }
            else
            {
                Console.WriteLine($"Cannot be negatiuve");
            }
        }
    }
    public void Deposit(double amount)
    {
        if (amount > 0)
        {
            Balance += amount;
            Console.WriteLine($"Deposited {amount}");
        }
    }

   public virtual void Withdraw(double amount)
    {
        if (amount > 0 && amount <=Balance)
        {
            Balance -= amount;
            Console.WriteLine($"{amount} withdrew successfully.");
        }
        else
        {
            Console.WriteLine("Insufficient balance");
        }
    }
}
