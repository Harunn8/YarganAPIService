using YarganCore.Entities.Base;

namespace YarganCore.Entities
{
    public class AutoTleInformations : BaseEntity
    {
        public string[] NoradIds { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public int ReRequestTime { get; set; }
    }
}