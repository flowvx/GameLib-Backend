using GameLib.Models;

namespace GameLib.Repositories
{
    public class GamingDeviceRepository
    {
        private readonly ILogger<GamingDeviceRepository> _logger;

        private StreamReader _sr;
        private StreamWriter _sw;
        private const string _filePath = "Datas/gaming_devices.json";

        public GamingDeviceRepository(ILogger<GamingDeviceRepository> logger)
        {
            _logger = logger;
        }

        public List<GamingDevice> Read()
        {
            _logger.LogInformation("Reading gaming devices from JSON file.");
            using (_sr = new StreamReader(_filePath))
            {
                var json = _sr.ReadToEnd();
                var gamingDevices = System.Text.Json.JsonSerializer.Deserialize<List<GamingDevice>>(json);
                return gamingDevices ?? new List<GamingDevice>();
            }
        }

        public bool Save(GamingDevice gamingDevice)
        {
            List<GamingDevice> gamingDevices = Read() ?? new List<GamingDevice>();
            GamingDevice existingDevice = gamingDevices.FirstOrDefault(d => d.Uuid == gamingDevice.Uuid);
            if(existingDevice != null)
            {
                return false;
            }

            gamingDevices.Add(gamingDevice);
            var json = System.Text.Json.JsonSerializer.Serialize(gamingDevices, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
            using (_sw = new StreamWriter(_filePath))
            {
                _sw.Write(json);
            }

            _logger.LogInformation("Gaming device saved to JSON file.");
            return true;
        }

        public bool Replace(GamingDevice gamingDevice)
        {
            List<GamingDevice> gamingDevices = Read() ?? new List<GamingDevice>();
            GamingDevice existingDevice = gamingDevices.FirstOrDefault(d => d.Uuid == gamingDevice.Uuid);
            if (existingDevice == null)
            {
                return false;
            }
            existingDevice.Update(gamingDevice);
            var json = System.Text.Json.JsonSerializer.Serialize(gamingDevices, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
            using (_sw = new StreamWriter(_filePath))
            {
                _sw.Write(json);
            }
            _logger.LogInformation("Gaming device updated in JSON file.");
            return true;
        }

        public void Delete(GamingDevice gamingDevice)
        {
            List<GamingDevice> gamingDevices = Read() ?? new List<GamingDevice>();
            gamingDevices.RemoveAll(d => d.Uuid == gamingDevice.Uuid);
            var json = System.Text.Json.JsonSerializer.Serialize(gamingDevices, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
            using (_sw = new StreamWriter(_filePath))
            {
                _sw.Write(json);
            }
            _logger.LogInformation("Gaming device deleted from JSON file.");
        }

    }
}
