namespace UserApplication.Responses
{
    public class RoleResponse
    {
        public Guid Id {  get; set; }
        public string Name { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime UpdateDate { get; set; }
    }
}