namespace MonitoringAPI.Settings
{
    public class MongoSettings
    {
        public string ConnectionString { get; set; }
        public string DatabaseName { get; set; }
        public MongoCollections Collections { get; set; }

        public class MongoCollections
        {
            public string ActiveAlarms { get; set; }
            public string HistoricalAlarms { get; set; }
        }
    }
}