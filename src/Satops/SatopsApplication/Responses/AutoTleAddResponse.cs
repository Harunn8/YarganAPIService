namespace SatopsApplication.Responses
{
    public class AutoTleAddResponse
    {
        public Guid Id { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string[] NoradIds { get; set; }
        public int ReRequestTime { get; set; }
    }
}