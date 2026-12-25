using TeknikServis.Entities;
using TeknikServis.Entities.DTOs;

namespace TeknikServis.Business.Abstract;

public interface IDeviceService
{
    Task<Device> AddDeviceAsync(DeviceCreateDto dto);
    Task<List<Device>> GetDevicesByUserIdAsync(int userId);
}