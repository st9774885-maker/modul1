using System;
using modul1.Transports;
using modul1.Payments;

namespace modul1
{
    class Program
    {
        static void Main(string[] args)
        {
            DeliveryService service = new DeliveryService();

            Bike bike = new Bike();
            Car car = new Car();
            Truck truck = new Truck();

            service.AddTransport(bike);
            service.AddTransport(car);
            service.AddTransport(truck);

            Order order1 = new Order(1, "Документи", 2, 5);
            Order order2 = new Order(2, "Побутова техніка", 20, 15);
            Order order3 = new Order(3, "Меблі", 100, 30);

            service.AddOrder(order1);
            service.AddOrder(order2);
            service.AddOrder(order3);

            service.ShowPrices(order1);
            service.ShowPrices(order2);
            service.ShowPrices(order3);

            Console.WriteLine("\n--- ПРИЗНАЧЕННЯ ТРАНСПОРТУ ---");

            service.AssignOrder(order1, bike);
            service.AssignOrder(order2, car);
            service.AssignOrder(order3, truck);

            service.AssignOrder(order1, bike);

            service.ShowOrders();

            Console.WriteLine("\n--- ДОСТАВКА ---");

            service.DeliverOrder(order1, new CardPayment());
            service.DeliverOrder(order2, new CashPayment());
            service.DeliverOrder(order3, new CardPayment());

            service.ShowOrders();
            service.ShowHistory();

            Console.ReadKey();
        }
    }
}
