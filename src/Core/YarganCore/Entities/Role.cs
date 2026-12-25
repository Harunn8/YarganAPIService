using YarganCore.Entities.Base;

namespace YarganCore.Entities
{
    public class Role : BaseEntity
    {
        public string Name { get; set; }
        public List<string> Permissions { get; set; }
    }
}