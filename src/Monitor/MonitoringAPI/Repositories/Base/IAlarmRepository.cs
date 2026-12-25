using YarganCore.Entities;

namespace MonitoringAPI.Repositories.Base
{
    public interface IAlarmRepository
    {
        Task<IReadOnlyList<Alarms>> GetAllActiveAlarm();
        Task<IReadOnlyList<Alarms>> GetActiveAlarmByDateRange(DateTime? startDate, DateTime? endDate);
        Task<IReadOnlyList<Alarms>> GetActiveAlarmBySeverity(AlarmSeverity severity);
        Task<IReadOnlyList<Alarms>> GetActiveAlarmByDeviceId(string deviceId);
        Task<IReadOnlyList<Alarms>> GetAllHistoricalAlarm();
        Task<IReadOnlyList<Alarms>> GetHistoricalALarmByDateRange(DateTime? startDate, DateTime? endDate);
        Task<IReadOnlyList<Alarms>> GetHistoricalALarmBySeverity(AlarmSeverity severity);
        Task<IReadOnlyList<Alarms>> GetHİstoricalAlarmByDeviceId(string deviceId);
    }
}