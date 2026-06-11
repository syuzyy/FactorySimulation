using System;

namespace FactorySimulation
{
    public class Machine
    {
        private int _counter;
        private string _type;
        private int _interval;
        private int _totalItems;
        private int _itemsProduced = 0;

        public Machine(int startId, string type, int interval, int totalItems)
        {
            _counter = startId;
            _type = type;
            _interval = interval;
            _totalItems = totalItems;
        }

        public bool ShouldProduce(int currentTick)
        {
            return currentTick % _interval == 0 && _itemsProduced < _totalItems;
        }

        public Item ProduceItem()
        {
            _itemsProduced++;
            return new Item { Id = _counter++, Type = _type };
        }

        public bool IsDone => _itemsProduced >= _totalItems;

    }
}
