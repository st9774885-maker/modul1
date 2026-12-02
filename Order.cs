using modul1.Transports;

namespace modul1
{
    class Order
    {
        public int Number;
        public string Description;
        public double Weight;
        public double Distance;
        public Transport AssignedTransport;

        public Order(int number, string description, double weight, double distance)
        {
            Number = number;
            Description = description;
            Weight = weight;
            Distance = distance;
            AssignedTransport = null;
        }

        public void ShowInfo()
        {
            Console.WriteLine("Номер: " + Number);
            Console.WriteLine("Опис: " + Description);
            Console.WriteLine("Вага: " + Weight + " кг");
            Console.WriteLine("Відстань: " + Distance + " км");
        }
    }
}
