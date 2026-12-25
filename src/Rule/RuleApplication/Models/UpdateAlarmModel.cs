namespace RuleApplication.Models
{
    public class UpdateAlarmModel : AddAlarmModel
    {
        Guid Id {  get; set; }
        public bool IsAck {  get; set; }
    }
}