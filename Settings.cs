using System;

namespace FactorySimulation
{
    public class Settings
    {
        public int TotalTicks { get; set; } = 35;
        public int StartItemId { get; set; } = 100;
        public int OrderLineCapacity { get; set; } = 5;
        public int StorageCapacityPerType { get; set; } = 50;
        public int StockCapacityPerType { get; set; } = 200;
        public int MinQualityCheckTicks { get; set; } = 1;
        public int MaxQualityCheckTicks { get; set; } = 3;
        public int QualityPassPercentage { get; set; } = 80;
        public int RandomSeed { get; set; } = 42;
        public int TransportArrivalInterval { get; set; } = 4;
        public int TransportCapacityPerArrival { get; set; } = 6;
        public int MachineAInterval { get; set; } = 1;
        public int MachineBInterval { get; set; } = 2;
        public int MachineCInterval { get; set; } = 3;
        public int MachineATotalItems { get; set; } = 35;
        public int MachineBTotalItems { get; set; } = 18;
        public int MachineCTotalItems { get; set; } = 12;
    }
}
