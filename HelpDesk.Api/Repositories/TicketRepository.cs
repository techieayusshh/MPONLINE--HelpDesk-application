using HelpDesk.Api.Data;
using HelpDesk.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Api.Repositories;

public class TicketRepository(HelpDeskDbContext context) : ITicketRepository
{
    public Task<List<Ticket>> GetAllTicketsAsync() => context.Tickets.OrderByDescending(x => x.CreatedDate).ToListAsync();
    public Task<Ticket?> GetTicketByIdAsync(int id) => context.Tickets.FindAsync(id).AsTask();
    public async Task<int> CreateTicketAsync(Ticket ticket) { context.Tickets.Add(ticket); await context.SaveChangesAsync(); return ticket.Id; }
    public async Task UpdateTicketAsync(Ticket ticket) { context.Tickets.Update(ticket); await context.SaveChangesAsync(); }
    public async Task DeleteTicketAsync(int id) { var ticket = await context.Tickets.FindAsync(id); if (ticket is not null) { context.Tickets.Remove(ticket); await context.SaveChangesAsync(); } }
    public Task<List<Ticket>> GetTicketsByStatusAsync(string status) => context.Tickets.Where(x => x.Status == status).OrderByDescending(x => x.CreatedDate).ToListAsync();
}
