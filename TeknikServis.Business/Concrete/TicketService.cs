using Microsoft.EntityFrameworkCore;
using TeknikServis.Business.Abstract;
using TeknikServis.DataAccess;
using TeknikServis.Entities;
using TeknikServis.Entities.DTOs;

namespace TeknikServis.Business.Concrete;

public class TicketService : ITicketService
{
    private readonly AppDbContext _context;

    public TicketService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Ticket> CreateTicketAsync(TicketCreateDto dto, string ipAddress)
    {
        var device = await _context.Devices.FirstOrDefaultAsync(d => d.Id == dto.DeviceId && d.IsActive);
        if (device == null)
            throw new KeyNotFoundException("Belirtilen cihaz sistemde bulunamadı.");

        var ticket = new Ticket
        {
            ProblemDescription = dto.ProblemDescription,
            DeviceId = dto.DeviceId,
            Status = "Pending"
        };

        await _context.Tickets.AddAsync(ticket);
        await _context.SaveChangesAsync();

        await _context.AuditLogs.AddAsync(new AuditLog
        {
            UserId = device.UserId,
            Action = "TicketCreated",
            EntityName = "Ticket",
            Details = $"Cihaz ID {dto.DeviceId} için yeni arıza kaydı açıldı.",
            IpAddress = ipAddress
        });
        await _context.SaveChangesAsync();

        return ticket;
    }

    public async Task<Ticket> CompleteTicketAsync(int ticketId, TicketCompleteDto dto, string ipAddress)
    {
        var ticket = await _context.Tickets.FirstOrDefaultAsync(t => t.Id == ticketId && t.IsActive);
        if (ticket == null)
            throw new KeyNotFoundException("Arıza kaydı bulunamadı.");

        if (dto.SparePartId.HasValue)
        {
            var part = await _context.SpareParts.FirstOrDefaultAsync(p => p.Id == dto.SparePartId.Value && p.IsActive);
            if (part == null)
                throw new KeyNotFoundException("Seçilen yedek parça bulunamadı.");

            if (part.StockQuantity <= 0)
            {
                ticket.Status = "WaitingForPart";
                await _context.SaveChangesAsync();
                throw new InvalidOperationException("Stokta yeterli yedek parça yok! Arıza 'Parça Bekliyor' durumuna alındı.");
            }

            part.StockQuantity -= 1;
            ticket.SparePartId = part.Id;
        }

        ticket.ServiceFee = dto.ServiceFee;
        ticket.Status = "Completed";

        await _context.AuditLogs.AddAsync(new AuditLog
        {
            Action = "TicketCompleted",
            EntityName = "Ticket",
            Details = $"Arıza ID {ticket.Id} tamamlandı. Ücret: {dto.ServiceFee} TL.",
            IpAddress = ipAddress
        });
        await _context.SaveChangesAsync();

        return ticket;
    }

    public async Task<List<Ticket>> GetAllTicketsAsync()
    {
        return await _context.Tickets
            .Include(t => t.Device)
            .Include(t => t.SparePart)
            .Where(t => t.IsActive)
            .ToListAsync();
    }
}
