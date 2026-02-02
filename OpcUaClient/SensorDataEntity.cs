namespace OpcUaClient
{
    public class SensorDataEntity
    {
        public int Id { get; set; }
        public string MachineType { get; set; }
        public string SensorType { get; set; }
        public double Value { get; set; }
        public string Unit { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
