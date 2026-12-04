using YarganCore.Entities;

namespace DeviceApplication.Models.Base
{
    public class AddBaseDeviceModel
    {
        public string Name { get; set; }
        public Guid PagId { get; set; }
        public CommunicationType CommunicationType { get; set; }
        public string? Version { get; set; }
        public string? VersionNote { get; set; }
        public string CommunicationData { get; set; }
    }

    public class BaseQueryModel
    {
        public List<Parameters> Parameters { get; set; }
        public string Query { get; set; }
        public bool IsActive { get; set; }
    }

    public class Parameters
    {
        public Guid Id { get; set; }
        public string ParameterName { set; get; }
    }
}