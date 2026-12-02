namespace modul1.Payments;

class CardPayment : IPayment
{
    public void Pay(double price)
    {
        Console.WriteLine("Оплата карткою: " + price + " грн");
    }
}
