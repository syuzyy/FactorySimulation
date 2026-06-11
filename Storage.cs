using System;

namespace FactorySimulation
{
    public class Storage
    {
        private Item[] _typeA;
        private Item[] _typeB;
        private Item[] _typeC;
        private int _countA = 0;
        private int _countB = 0;
        private int _countC = 0;
        private int _capacity;

        public Storage(int capacityPerType)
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

            Console.WriteLine($"Storage full for type {item.Type}!");
            return false;
        }

        public Item[] TakeItemsByType(string type, int amount)
        {
            if (type == "A") return TakeFromArray(ref _typeA, ref _countA, amount);
            if (type == "B") return TakeFromArray(ref _typeB, ref _countB, amount);
            if (type == "C") return TakeFromArray(ref _typeC, ref _countC, amount);
            return new Item[0];
        }

        private Item[] TakeFromArray(ref Item[] array, ref int count, int amount)
        {
            int toTake = amount < count ? amount : count;
            Item[] taken = new Item[toTake];

            for (int i = 0; i < toTake; i++)
            {
                taken[i] = array[i];
            }

            for (int i = 0; i < count - toTake; i++)
            {
                array[i] = array[i + toTake];
            }

            count -= toTake;
            return taken;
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
