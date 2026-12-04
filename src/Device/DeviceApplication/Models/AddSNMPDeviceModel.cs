using DeviceApplication.Models.Base;

namespace DeviceApplication.Models
{
    public class AddSNMPDeviceModel : AddBaseDeviceModel
    {
        List<SNMPCommunicationData> SNMPCommunicationData { get; set; }
    }

    public class SNMPCommunicationData
    {
        public SNMPVersion SNMPVersion { get; set; }
        public string ReadCommunity { get; set; }
        public string WriteCommunity { get; set; }
        public List<SNMPQueryModel> Queries { get; set; }
    }

    public class SNMPQueryModel : BaseQueryModel { }

    public enum SNMPVersion
    {
        V1 = 1,
        V2 = 2,
        V3 = 3
    }
}