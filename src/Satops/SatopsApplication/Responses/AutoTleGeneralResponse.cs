namespace SatopsApplication.Responses
{
    public class AutoTleGeneralResponse
    {
        public Guid Id { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string[] NoradIds { get; set; }
        public int ReRequestTime { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime UpdateDate { get; set; }
    }
}