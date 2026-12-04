namespace SatopsApplication.Models
{
    public class WhoAmIResponseModel
    {
        public bool logged_in { get; set; }
        public string identity { get; set; }
        public string session_expiration { get; set; }
    }
}