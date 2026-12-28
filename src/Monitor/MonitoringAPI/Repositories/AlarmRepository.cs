using MonitoringAPI.Repositories.Base;
using YarganCore.AppDbContext;
using YarganCore.Entities;
using YarganCore.Repositories;

namespace MonitoringAPI.Repositories
{
    public class AlarmRepository : Repository<Alarms>
    {
        private readonly YarganAppDbContext _dbContext;

        public AlarmRepository(YarganAppDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }


        public Task<IReadOnlyList<Alarms>> GetActiveAlarmByDateRange(DateTime? startDate, DateTime? endDate)
        {
            throw new NotImplementedException();
        }

        public Task<IReadOnlyList<Alarms>> GetActiveAlarmByDeviceId(string deviceId)
        {
            throw new NotImplementedException();
        }

        public Task<IReadOnlyList<Alarms>> GetActiveAlarmBySeverity(AlarmSeverity severity)
        {
            throw new NotImplementedException();
        }

        public Task<IReadOnlyList<Alarms>> GetAllActiveAlarm()
        {
            throw new NotImplementedException();
        }

        public Task<IReadOnlyList<Alarms>> GetAllHistoricalAlarm()
        {
            throw new NotImplementedException();
        }

        public Task<IReadOnlyList<Alarms>> GetHistoricalALarmByDateRange(DateTime? startDate, DateTime? endDate)
        {
            throw new NotImplementedException();
        }

        public Task<IReadOnlyList<Alarms>> GetHistoricalALarmBySeverity(AlarmSeverity severity)
        {
            throw new NotImplementedException();
        }

        public Task<IReadOnlyList<Alarms>> GetHİstoricalAlarmByDeviceId(string deviceId)
        {
            throw new NotImplementedException();
        }
    }
}
