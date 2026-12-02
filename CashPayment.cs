namespace modul1.Payments;

class CashPayment : IPayment
{
    public void Pay(double price)
    {
        Console.WriteLine("Оплата готівкою: " + price + " грн");
    }
}
