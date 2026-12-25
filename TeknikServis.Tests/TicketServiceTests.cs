using Microsoft.EntityFrameworkCore;
using TeknikServis.Business.Concrete;
using TeknikServis.DataAccess;
using TeknikServis.Entities;
using TeknikServis.Entities.DTOs;
using Xunit;

namespace TeknikServis.Tests;

public class TicketServiceTests
{
    private AppDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

            return new AppDbContext(options);
    }

    [Fact]
    public async Task CompleteTicket_WhenStockIsZero_ShouldThrowExceptionAndSetWaitingForPart()
    {
        using var context = CreateInMemoryContext();
        var part = new SparePart {PartName = "Laptop ekran", PartCode = "SCR-01", StockQuantity = 0, UnitPrice = 2500};
        var ticket = new Ticket { ProblemDescription = "Ekran kırık", DeviceId = 1, Status ="Pending"};
        

        await context.SpareParts.AddAsync(part);
        await context.Tickets.AddAsync(ticket);
        await context.SaveChangesAsync();

        var service = new TicketService(context);
        var dto = new TicketCompleteDto {ServiceFee = 500, SparePartId = part.Id };

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CompleteTicketAsync(ticket.Id, dto, "127.0.0.1"));

            var updatedTicket = await context.Tickets.FindAsync(ticket.Id);
            Assert.Equal("WaitingForPart", updatedTicket?.Status);
    }
}

