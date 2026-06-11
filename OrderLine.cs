using System;

namespace FactorySimulation
{
    public class OrderLine
    {
        private Item[] _items;
        private int _count = 0;
        private int _capacity;

        public OrderLine(int capacity)
        {
            _capacity = capacity;
            _items = new Item[capacity];
        }

        public bool TryAddItem(Item item)
        {
            if (_count >= _capacity)
            {
                Console.WriteLine("Order line is full");
                return false;
            }

            _items[_count] = item;
            _count++;
            return true;
        }

        public Item TakeItem()
        {
            Item item = _items[0];

            for (int i = 0; i < _count - 1; i++)
            {
                _items[i] = _items[i + 1];
            }

            _count--;
            return item;
        }

        public int Count => _count;
    }
}
