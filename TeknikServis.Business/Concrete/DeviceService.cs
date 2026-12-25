using Microsoft.EntityFrameworkCore;
using TeknikServis.Business.Abstract;
using TeknikServis.DataAccess;
using TeknikServis.Entities;
using TeknikServis.Entities.DTOs;

namespace TeknikServis.Business.Concrete;

public class DeviceService : IDeviceService
{
    private readonly AppDbContext _context;

    public DeviceService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Device> AddDeviceAsync(DeviceCreateDto dto)
    {
        bool userExists = await _context.Users.AnyAsync(u => u.Id == dto.UserId && u.IsActive);
        if (!userExists)
        throw new KeyNotFoundException("Belirtilen müşteri sistemde bulunamadı.");

        var device = new Device
        {
            Brand = dto.Brand,
            Model = dto.Model,
            SerialNumber = dto.SerialNumber,
            UserId = dto.UserId
        };

        await _context.Devices.AddAsync(device);
        await _context.SaveChangesAsync();
        return device;
    }

    public async Task<List<Device>> GetDevicesByUserIdAsync(int userId)
    {
        return await _context.Devices
        .Where(d => d.UserId == userId && d.IsActive)
        .ToListAsync();
    }
}