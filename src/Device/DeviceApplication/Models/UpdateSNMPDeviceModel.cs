using DeviceApplication.Models.Base;

namespace DeviceApplication.Models
{
    public class UpdateSNMPDeviceModel : UpdateBaseDeviceModel
    {
        public List<SNMPCommunicationData> CommunicationData { get; set; }
    }
}