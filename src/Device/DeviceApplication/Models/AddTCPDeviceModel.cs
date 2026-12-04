using DeviceApplication.Models.Base;

namespace DeviceApplication.Models
{
    public class AddTCPDeviceModel : AddBaseDeviceModel
    {
        public List<TCPCommunicationData> TCPCommunicationData {  get; set; }
    }

    public class TCPCommunicationData : BaseQueryModel
    {
        public string EncodingType { get; set; }
        public string FormatType { get; set; }
        public bool IsCarriageReturn { get; set; }
        public bool IsLineFeed {  get; set; }
    }
}