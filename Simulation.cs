using System;

namespace FactorySimulation
{
    public class Simulation
    {
        private Settings _settings;
        private Random _random;
        private Machine _machineA, _machineB, _machineC;
        private OrderLine _orderLine;
        private QualityChecker _qualityChecker;
        private Storage _storage;
        private Stock _stock;
        private TransportCar _transportCar;

        public Simulation()
        {
            _settings = new Settings();
            _random = new Random(_settings.RandomSeed);
            _machineA = new Machine(_settings.StartItemId, "A", _settings.MachineAInterval, _settings.MachineATotalItems);
            _machineB = new Machine(_settings.StartItemId + 35, "B", _settings.MachineBInterval, _settings.MachineBTotalItems);
            _machineC = new Machine(_settings.StartItemId + 53, "C", _settings.MachineCInterval, _settings.MachineCTotalItems);
            _orderLine = new OrderLine(_settings.OrderLineCapacity);
            _qualityChecker = new QualityChecker(_settings.MinQualityCheckTicks, _settings.MaxQualityCheckTicks, _settings.QualityPassPercentage, _random);
            _storage = new Storage(_settings.StorageCapacityPerType);
            _stock = new Stock(_settings.StockCapacityPerType);
            _transportCar = new TransportCar(_settings.TransportArrivalInterval, _settings.TransportCapacityPerArrival);
        }

        public void Run()
        {
            Console.WriteLine(" Factory Simulation Started \n");

            bool autoComplete = _settings.TotalTicks == -1;
            int tick = 1;

            while (true)
            {
                Console.WriteLine($"\n-- Tick {tick} --");

                ProduceTick(tick);
                QualityTick();
                TransportTick(tick);
                PrintState();

                bool allDone = _machineA.IsDone && _machineB.IsDone && _machineC.IsDone
                               && _orderLine.Count == 0
                               && !_qualityChecker.IsBusy;

                if (autoComplete && allDone) break;
                if (!autoComplete && tick >= _settings.TotalTicks) break;

                tick++;
            }

            Console.WriteLine("\n Simulation Complete");
            Console.WriteLine($"Final Stock: A={_stock.CountByType("A")} B={_stock.CountByType("B")} C={_stock.CountByType("C")}");
        }

        private void ProduceTick(int tick)
        {
            if (_machineA.ShouldProduce(tick)) _orderLine.TryAddItem(_machineA.ProduceItem());
            if (_machineB.ShouldProduce(tick)) _orderLine.TryAddItem(_machineB.ProduceItem());
            if (_machineC.ShouldProduce(tick)) _orderLine.TryAddItem(_machineC.ProduceItem());
        }

        private void QualityTick()
        {
            if (!_qualityChecker.IsBusy && _orderLine.Count > 0)
            {
                Item item = _orderLine.TakeItem();
                _qualityChecker.StartProcessing(item);
                Console.WriteLine($"Quality checker started processing item {item.Id}");
            }

            Item passed = _qualityChecker.Tick();
            if (passed != null)
            {
                _storage.AddItem(passed);
            }
        }

        private void TransportTick(int tick)
        {
            if (_transportCar.ShouldArrive(tick))
            {
                _transportCar.Transport(_storage, _stock, tick);
            }
        }

        private void PrintState()
        {
            Console.WriteLine($"  OrderLine: {_orderLine.Count} items");
            Console.WriteLine($"  Storage: A={_storage.CountByType("A")} B={_storage.CountByType("B")} C={_storage.CountByType("C")}");
            Console.WriteLine($"  Stock: A={_stock.CountByType("A")} B={_stock.CountByType("B")} C={_stock.CountByType("C")}");
        }
    }
}
