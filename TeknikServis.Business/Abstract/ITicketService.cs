using TeknikServis.Entities;
using TeknikServis.Entities.DTOs;

namespace TeknikServis.Business.Abstract;

public interface ITicketService
{
    Task<Ticket> CreateTicketAsync(TicketCreateDto dto, string ipAddress);
    Task<Ticket> CompleteTicketAsync(int ticketId, TicketCompleteDto dto, string ipAddress);
    Task<List<Ticket>> GetAllTicketsAsync(); 
}
