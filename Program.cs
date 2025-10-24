namespace Task5;

internal class Program
{
    static void Main(string[] args)
    {
        StandartCard standartCard = new StandartCard("90123456", "Durdane Farzaliyeva", 1000.0, 50);
        PremiumCard premiumCard = new PremiumCard("234567", "Gunay Huseynli", 2000.0, 100);
        BusinessCard businessCard = new BusinessCard("4756287", "Adila Melikzade", 3000.0, 150);
        standartCard.Withdraw(100);
        premiumCard.Withdraw(200);
        businessCard.Withdraw(300);
    }
}
