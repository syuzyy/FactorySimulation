using System;

namespace FactorySimulation
{
    public class QualityChecker
    {
        private int _minTicks;
        private int _maxTicks;
        private int _passPercentage;
        private Random _random;

        private Item _currentItem = null;
        private int _ticksRemaining = 0;

        public QualityChecker(int minTicks, int maxTicks, int passPercentage, Random random)
        {
            _minTicks = minTicks;
            _maxTicks = maxTicks;
            _passPercentage = passPercentage;
            _random = random;
        }

        public bool IsBusy => _currentItem != null;

        public void StartProcessing(Item item)
        {
            _currentItem = item;
            _ticksRemaining = _random.Next(_minTicks, _maxTicks + 1);
        }

        public Item Tick()
        {
            if (_currentItem == null) return null;

            _ticksRemaining--;

            if (_ticksRemaining <= 0)
            {
                Item processed = _currentItem;
                _currentItem = null;

                bool passed = _random.Next(0, 100) < _passPercentage;

                if (passed)
                {
                    Console.WriteLine($"Item {processed.Id} PASSED quality check.");
                    return processed;
                }
                else
                {
                    Console.WriteLine($"Item {processed.Id} FAILED quality check.");
                    return null;
                }
            }

            return null;
        }
    }
}
