using DeviceApplication.Models.Base;

namespace DeviceApplication.Models
{
    public class UpdateTCPModel : UpdateBaseDeviceModel
    {
        public List<TCPCommunicationData> CommunicationData { get; set; }
    }
}