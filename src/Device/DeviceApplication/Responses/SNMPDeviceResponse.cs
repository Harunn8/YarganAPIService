using DeviceApplication.Models;
using DeviceApplication.Responses.Base;

namespace DeviceApplication.Responses
{
    public class SNMPDeviceResponse : BaseDeviceResponse
    {
        public List<SNMPCommunicationData> CommunicationData { get; set; }
    }
}