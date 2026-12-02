using System;
using System.Collections.Generic;
using modul1.Transports;
using modul1.Payments;

namespace modul1
{
    class DeliveryService
    {
        List<Transport> transports = new List<Transport>();
        List<Order> orders = new List<Order>();
        List<Order> history = new List<Order>();

        public void AddTransport(Transport transport)
        {
            transports.Add(transport);
        }

        public void AddOrder(Order order)
        {
            orders.Add(order);
            Console.WriteLine("Створено замовлення №" + order.Number);
        }

        public void ShowPrices(Order order)
        {
            Console.WriteLine("\nВартість доставки замовлення №" + order.Number);

            foreach (Transport transport in transports)
            {
                if (transport.CanTake(order))
                {
                    Console.WriteLine(transport.Name + ": " +
                        transport.CalculateCost(order) + " грн");
                }
                else
                {
                    Console.WriteLine(transport.Name + ": не може взяти замовлення");
                }
            }
        }

        public void AssignOrder(Order order, Transport transport)
        {
            if (!orders.Contains(order))
            {
                Console.WriteLine("Замовлення не знайдено!");
            }
            else if (order.AssignedTransport != null)
            {
                Console.WriteLine("Замовлення вже призначене!");
            }
            else if (transport.IsBusy)
            {
                Console.WriteLine(transport.Name + " вже зайнятий!");
            }
            else if (!transport.CanTake(order))
            {
                Console.WriteLine(transport.Name + " не може взяти це замовлення!");
            }
            else
            {
                transport.IsBusy = true;
                order.AssignedTransport = transport;

                Console.WriteLine("Замовлення №" + order.Number +
                    " призначено на " + transport.Name);
            }
        }

        public void DeliverOrder(Order order, IPayment payment)
        {
            if (order.AssignedTransport == null)
            {
                Console.WriteLine("Замовлення ще не призначене!");
                return;
            }

            double price = order.AssignedTransport.CalculateCost(order);

            payment.Pay(price);

            Console.WriteLine("Замовлення №" + order.Number + " доставлено!");

            order.AssignedTransport.IsBusy = false;
            order.AssignedTransport = null;

            orders.Remove(order);
            history.Add(order);
        }

        public void ShowOrders()
        {
            Console.WriteLine("\n--- АКТИВНІ ЗАМОВЛЕННЯ ---");

            foreach (Order order in orders)
            {
                order.ShowInfo();

                if (order.AssignedTransport != null)
                {
                    Console.WriteLine("Транспорт: " +
                        order.AssignedTransport.Name);
                }
                else
                {
                    Console.WriteLine("Транспорт не призначено");
                }

                Console.WriteLine();
            }
        }

        public void ShowHistory()
        {
            Console.WriteLine("\n--- ІСТОРІЯ ДОСТАВОК ---");

            foreach (Order order in history)
            {
                order.ShowInfo();
                Console.WriteLine();
            }
        }
    }
}
