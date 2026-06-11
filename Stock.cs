using System;

namespace FactorySimulation
{
    public class Stock
    {
        private Item[] _typeA;
        private Item[] _typeB;
        private Item[] _typeC;
        private int _countA = 0;
        private int _countB = 0;
        private int _countC = 0;
        private int _capacity;

        public Stock(int capacityPerType)
        {
            _capacity = capacityPerType;
            _typeA = new Item[capacityPerType];
            _typeB = new Item[capacityPerType];
            _typeC = new Item[capacityPerType];
        }

        public bool AddItem(Item item)
        {
            if (item.Type == "A" && _countA < _capacity)
            {
                _typeA[_countA++] = item;
                return true;
            }
            else if (item.Type == "B" && _countB < _capacity)
            {
                _typeB[_countB++] = item;
                return true;
            }
            else if (item.Type == "C" && _countC < _capacity)
            {
                _typeC[_countC++] = item;
                return true;
            }

            Console.WriteLine($"Stock full for type {item.Type}!");
            return false;
        }

        public int CountByType(string type)
        {
            if (type == "A") return _countA;
            if (type == "B") return _countB;
            if (type == "C") return _countC;
            return 0;
        }
    }
}
