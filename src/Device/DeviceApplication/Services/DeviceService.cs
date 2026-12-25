using AutoMapper;
using DeviceApplication.Models;
using DeviceApplication.Models.Base;
using DeviceApplication.Responses;
using DeviceApplication.Responses.Base;
using DeviceApplication.Services.Base;
using Helpers.TokenInformation;
using Helpers.UserLogService.Model;
using Helpers.UserLogService.Service.Base;
using YarganCore.Entities;
using YarganCore.Repositories;

namespace DeviceApplication.Services
{
    public class DeviceService : IDeviceService
    {
        private readonly DeviceRepository _repository;
        private readonly DataInUseRepository _dataInUseRepository;
        private readonly IMapper _mapper;
        private readonly IUserLogService _userLog;
        private readonly ITokenInformationService _tokenInformation;

        public DeviceService(DeviceRepository repository, DataInUseRepository dataInUseRepository, IMapper mapper, IUserLogService userLog, ITokenInformationService tokenInformation)
        {
            _repository = repository;
            _dataInUseRepository = dataInUseRepository;
            _mapper = mapper;
            _userLog = userLog;
            _tokenInformation = tokenInformation;
        }

        #region GETs
        public async Task<IReadOnlyList<BaseDeviceResponse>> GetAllDevice() => _mapper.Map<IReadOnlyList<BaseDeviceResponse>>(await _repository.GetAllAsync());

        public async Task<BaseDeviceResponse> GetDeviceById(Guid id) => _mapper.Map<BaseDeviceResponse>(await _repository.GetById(id));

        public async Task<IReadOnlyList<BaseDeviceResponse>> GetDevicesByPagId(Guid pagId) => _mapper.Map<IReadOnlyList<BaseDeviceResponse>>(await _repository.GetDevicesByPagId(pagId));

        public async Task<IReadOnlyList<SNMPDeviceResponse>> GetSNMPDevices() => _mapper.Map<IReadOnlyList<SNMPDeviceResponse>>(await _repository.GetSNMPDevices());

        public async Task<IReadOnlyList<TCPDeviceResponse>> GetTCPDevices() => _mapper.Map<IReadOnlyList<TCPDeviceResponse>>(await _repository.GetTCPDevices());

        #endregion

        #region ADDs

        public async Task<SNMPDeviceResponse> AddSNMPDevice(AddSNMPDeviceModel addSnmpModel) => await AddDeviceAsync<AddSNMPDeviceModel, SNMPDeviceResponse>(addSnmpModel);
        public async Task<TCPDeviceResponse> AddTCPDevice(AddTCPDeviceModel addTcpModel) => await AddDeviceAsync<AddTCPDeviceModel, TCPDeviceResponse>(addTcpModel);

        private async Task<TResponse> AddDeviceAsync<TEntity, TResponse>(TEntity addDeviceModel) where TEntity : AddBaseDeviceModel where TResponse : BaseDeviceResponse
        {
            var entity = _mapper.Map<Devices>(addDeviceModel);

            await _repository.AddAsync(entity);

            var response = _mapper.Map<TResponse>(entity);

            await WriteUserLog(nameof(AddDeviceAsync), $"{response.Name} was add", LogType.Add);

            return response;
        }

        #endregion

        #region UPDATEs

        public async Task<SNMPDeviceResponse> UpdateSNMPDevice(UpdateSNMPDeviceModel updateSnmpDeviceModel) => await UpdateDeviceAsync<UpdateSNMPDeviceModel, SNMPDeviceResponse>(updateSnmpDeviceModel);

        public async Task<TCPDeviceResponse> UpdateTCPDevice(UpdateTCPModel updateTcpDeviceModel) => await UpdateDeviceAsync<UpdateTCPModel, TCPDeviceResponse>(updateTcpDeviceModel);

        private async Task<TResponse> UpdateDeviceAsync<TEntity, TResponse>(TEntity updateModel) where TEntity : UpdateBaseDeviceModel where TResponse : BaseDeviceResponse
        {
            var entity = _mapper.Map<Devices>(updateModel);

            var response = await _repository.UpdateAsync(entity);

            await WriteUserLog(nameof(UpdateDeviceAsync), $"{response.Name} was updated", LogType.Update);

            return _mapper.Map<TResponse>(response);
        }

        #endregion

        #region DELETE
        public async Task<bool> DeleteDevice(Guid id)
        {
            var device = await GetDeviceById(id);

            var response = await _repository.Delete(id);

            await WriteUserLog(nameof(DeleteDevice), $"{device.Name} was deleted", LogType.Delete);

            return response;
        }

        #endregion

        #region LOGGER

        private async Task WriteUserLog(string methodName, string description, LogType logType)
        {
            var logModel = new UserLogs
            {
                AppName = nameof(DeviceService),
                MethodName = methodName,
                Description = description,
                TimeStamp = DateTime.Now,
                LogType = logType
            };

            await _userLog.SetEventLog(logModel);
        }

        #endregion
    }
}