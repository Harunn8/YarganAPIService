namespace SatopsApplication.Exceptions
{
    public class DefaultScriptNotFoundException : Exception
    {
        public DefaultScriptNotFoundException(Guid scriptId)
            : base($"Default pass script ({scriptId}) not found in Scripts table. Passes could not schedule") { }
    }
}
