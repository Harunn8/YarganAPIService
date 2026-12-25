using FluentValidation;
using YarganCore.Entities;

namespace RuleApplication.Responses
{
    public class AlarmResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public Guid PagDeviceId { get; set; }
        public Guid ParameterId { get; set; }
        public string FirstThreshold { get; set; }
        public string? SecondThreshold { get; set; }
        public string Description { get; set; }
        public string FirstCondition { get; set; }
        public string? SecondCondition { get; set; }
        public AlarmSeverity Severity { get; set; }
        public DateTime UpdateDate { get; set; }
    }
}