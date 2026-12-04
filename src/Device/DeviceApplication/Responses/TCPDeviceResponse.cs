using DeviceApplication.Models;
using DeviceApplication.Responses.Base;

namespace DeviceApplication.Responses
{
    public class TCPDeviceResponse : BaseDeviceResponse
    {
        public List<TCPCommunicationData> CommunicationData { get; set; }
    }
}