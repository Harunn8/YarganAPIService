using YarganCore.Entities.Base;

namespace YarganCore.Entities
{
    public class Alarms : BaseEntity
    {
        public string Name { get; set; }
        public Guid PagDeviceId { get; set; }
        public Guid ParameterId { get; set; }
        public string FirstThreshold { get; set; }
        public string? SecondThreshold { get; set; }
        public string Description { get; set; }
        public string FirstCondition { get; set; }
        public string? SecondCondition { get; set; }
        public AlarmSeverity Severity { get; set; }
        public bool IsAck {  get; set; }
    }

    public enum AlarmSeverity
    {
        Normal,
        Low,
        Medium,
        High,
        Critical,
        CriticalHigh
    }
}