using YarganCore.Entities.Base;

namespace YarganCore.Entities
{
    public class DataInUse : BaseEntity
    {
        public DataType DataType { get; set; }
        public string EntityName { get; set; }
        public Guid? EntityId { get; set; }
        public Guid DeviceId { get; set; }
    }

    public enum DataType
    {
        Parameter,
        Alarm,
        PagDevice
    }
}