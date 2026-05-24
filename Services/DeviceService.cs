using GameLib.Models;
using GameLib.Repositories;

namespace GameLib.Services
{
    public class DeviceService
    {
        private readonly GamingDeviceRepository _deviceRepo;
        private readonly ILogger<DeviceService> _logger;

        public DeviceService(GamingDeviceRepository deviceRepo, ILogger<DeviceService> logger)
        {
            _deviceRepo = deviceRepo;
            _logger = logger;
        }

        public List<GamingDevice> GetDevices()
        {
            List<GamingDevice> devices = _deviceRepo.Read();
            return devices;
        }

        public GamingDevice GetOneDevice(string deviceUuid)
        {
            List<GamingDevice> devices = _deviceRepo.Read();

            GamingDevice oneDevice = devices.Where(gd => gd.Uuid == deviceUuid).FirstOrDefault();

            if (oneDevice == null)
            {
                return null;
            }

            return oneDevice;
        }

        public GamingDevice CreateDevice(GamingDevice device)
        {
            device.Uuid = Guid.NewGuid().ToString();
            _deviceRepo.Save(device);
            return device;
        }

        public GamingDevice UpdateDevice(GamingDevice device, string deviceUuid)
        {
            List<GamingDevice> devices = _deviceRepo.Read();

            GamingDevice updateDevice = devices.Where(gd => gd.Uuid == deviceUuid).FirstOrDefault();

            if (updateDevice == null)
            {
                return null;
            }

            updateDevice.Update(device);

            _deviceRepo.Replace(updateDevice);

            return updateDevice;
        }

        public void DeleteDevice(string deviceUuid)
        {
            List<GamingDevice> devices = _deviceRepo.Read();

            GamingDevice deviceToDelete = devices.Where(gd => gd.Uuid == deviceUuid).FirstOrDefault();
            
            _deviceRepo.Delete(deviceToDelete);
        }

        public List<GamingDevice> FindDevices(string search)
        {
            _logger.LogInformation("Fetching all devices.");
            var devices = _deviceRepo.Read();
            if (search == null)
            {
                return devices;
            }
            else
            {
                return devices.Where(gd => gd.Name.Contains(search, StringComparison.OrdinalIgnoreCase) || gd.Constructor.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();
            }
        }
    }
}
