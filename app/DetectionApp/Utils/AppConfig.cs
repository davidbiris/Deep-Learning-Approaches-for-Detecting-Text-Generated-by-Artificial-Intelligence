using Newtonsoft.Json;

namespace DetectionApp.Utils
{
    public class AppConfig
    {
        public string Key { get; set; }
        public string ConnectionString { get; set; }
        public string StorageKey { get; set; }
        public string StorageConnectionString { get; set; }

        public AppConfig()
        {
            Key = ConnectionString = StorageKey = StorageConnectionString = "";
            var json = File.ReadAllText("E:\\Facultate\\Licenta\\App\\DetectionApp\\DetectionApp\\appdata.json");
            var settings = JsonConvert.DeserializeObject<AppSettings>(json);
            if (settings != null)
            {
                Key = settings.Key;
                ConnectionString = settings.ConnectionString;
                StorageKey = settings.StorageKey;
                StorageConnectionString = settings.StorageConnectionString;
            }
        }
    }

    public class AppSettings
    {
        public string Key { get; set; } = string.Empty;
        public string ConnectionString { get; set; } = string.Empty;
        public string StorageKey { get; set; } = string.Empty;
        public string StorageConnectionString { get; set; } = string.Empty;
    }
}
