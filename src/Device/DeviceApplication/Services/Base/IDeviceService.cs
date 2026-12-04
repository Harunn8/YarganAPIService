using DeviceApplication.Models;
using DeviceApplication.Responses;
using DeviceApplication.Responses.Base;

namespace DeviceApplication.Services.Base
{
    public interface IDeviceService
    {
        Task<IReadOnlyList<BaseDeviceResponse>> GetAllDevice();
        Task<BaseDeviceResponse> GetDeviceById(Guid id);
        Task<IReadOnlyList<SNMPDeviceResponse>> GetSNMPDevices();
        Task<IReadOnlyList<TCPDeviceResponse>> GetTCPDevices();
        Task<IReadOnlyList<BaseDeviceResponse>> GetDevicesByPagId(Guid pagId);
        Task<SNMPDeviceResponse> AddSNMPDevice(AddSNMPDeviceModel addSnmpModel);
        Task<TCPDeviceResponse> AddTCPDevice(AddTCPDeviceModel addTcpModel);
        Task<bool> DeleteDevice(Guid id);
        Task<SNMPDeviceResponse> UpdateSNMPDevice(UpdateSNMPDeviceModel updateSnmpDeviceModel);
        Task<TCPDeviceResponse> UpdateTCPDevice(UpdateTCPModel updateTcpDeviceModel);
    }
}