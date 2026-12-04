using YarganCore.Entities;

namespace DeviceApplication.Models.Base
{
    public class UpdateBaseDeviceModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public Guid PagId { get; set; }
        public CommunicationType CommunicationType { get; set; }
        public string? Version { get; set; }
        public string? VersionNote { get; set; }
    }
}