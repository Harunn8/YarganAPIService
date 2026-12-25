using AutoMapper;
using EventBusBrokers.Services.Base;
using Newtonsoft.Json;
using RuleApplication.Models;
using RuleApplication.Responses;
using RuleApplication.Services.Base;
using YarganCore.Entities;
using YarganCore.Repositories;

namespace RuleApplication.Services
{
    public class CronPolicyService : ICronPolicyService
    {
        private readonly CronPolicyRepository _repository;
        private readonly IMqttConnection _mqtt;
        private readonly IMapper _mapper;

        public CronPolicyService(CronPolicyRepository repository, IMqttConnection mqtt, IMapper mapper)
        {
            _repository = repository;
            _mqtt = mqtt;
            _mapper = mapper;
        }

        public async Task<CronPolicyResponse> AddCronPolicy(AddCronPolicyModel addCronPolicyModel)
        {
            var entity = _mapper.Map<CronPolicies>(addCronPolicyModel);

            var response = await _repository.AddAsync(entity);

            return _mapper.Map<CronPolicyResponse>(response);
        }

        public async Task<bool> DeleteCronPolicy(Guid id) => await _repository.Delete(id);

        public async Task<List<CronPolicyResponse>> GetActiveCronJob() => _mapper.Map<List<CronPolicyResponse>>(await _repository.GetActiveJobs());

        public async Task<List<CronPolicyResponse>> GetAllCronPolicy() => _mapper.Map<List<CronPolicyResponse>>(await _repository.GetAllAsync());

        public async Task<CronPolicyResponse> GetCronPolicyById(Guid id) => _mapper.Map<CronPolicyResponse>(await _repository.GetCronJobById(id));

        public async Task<bool> StartOrStopCronPolicy(CronJobStatusModel statusModel)
        {
            var cronPolicy = await _repository.GetCronJobById(statusModel.Id);

            if (cronPolicy == null) return false;

            cronPolicy.IsRunning = statusModel.Status;
            cronPolicy.UpdateDate = DateTime.Now;

            var response = JsonConvert.SerializeObject(_mapper.Map<CronPolicyResponse>(await _repository.UpdateAsync(cronPolicy)));

            if(!statusModel.Status) _mqtt.PublishMessageAsync("RuleEngine/DeleteCronJob", $"{response}");

            else _mqtt.PublishMessageAsync("RuleEngine/Run", $"{response}");

            return response != null ? true : false;
        }

        public async Task<CronPolicyResponse> UpdateCronPolicy(UpdateCronPolicyModel updateCronPolicyModel)
        {
            var entity = _mapper.Map<CronPolicies>(updateCronPolicyModel);

            await _repository.UpdateAsync(entity);

            return _mapper.Map<CronPolicyResponse>(entity);
        }
    }
}