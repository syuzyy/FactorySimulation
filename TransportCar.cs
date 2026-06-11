using System;

namespace FactorySimulation
{
    public class TransportCar
    {
        private int _arrivalInterval;
        private int _capacityPerArrival;

        public TransportCar(int arrivalInterval, int capacityPerArrival)
        {
            _arrivalInterval = arrivalInterval;
            _capacityPerArrival = capacityPerArrival;
        }

        public bool ShouldArrive(int currentTick)
        {
            return currentTick % _arrivalInterval == 0;
        }

        public void Transport(Storage storage, Stock stock, int currentTick)
        {
            Console.WriteLine($"--- Transport arrived at tick {currentTick} ---");

            string[] types = { "A", "B", "C" };

            foreach (string type in types)
            {
                Item[] items = storage.TakeItemsByType(type, _capacityPerArrival);

                foreach (Item item in items)
                {
                    stock.AddItem(item);
                    Console.WriteLine($"  Transported item {item.Id} (Type {item.Type}) to Stock");
                }
            }
        }
    }
}
