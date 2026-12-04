namespace SatopsApplication.Responses
{
    public class AutoTleResponse
    {
        public List<string> ActiveTle { get; set; }
        public string[] NoradIds { get; set; }
        public DateTime UpdateDate {  get; set; } = DateTime.Now;
    }
}