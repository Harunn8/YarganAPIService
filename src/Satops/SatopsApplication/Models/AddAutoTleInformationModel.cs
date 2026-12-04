namespace SatopsApplication.Models
{
    public class AddAutoTleInformationModel
    {
        public string[] NoradIds { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public int ReRequestTime { get; set; }
    }
}