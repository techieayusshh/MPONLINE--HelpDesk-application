using HelpDesk.Mvc.Models;

namespace HelpDesk.Mvc.Services;

public interface ITicketService
{
    Task<IReadOnlyList<TicketViewModel>> GetAllTicketsAsync();
    Task<TicketViewModel?> GetTicketByIdAsync(int id);
    Task<IReadOnlyList<TicketViewModel>> GetTicketsByStatusAsync(string status);
    Task<bool> CreateTicketAsync(TicketViewModel ticket);
    Task<bool> UpdateTicketAsync(int id, TicketViewModel ticket);
    Task<bool> DeleteTicketAsync(int id);
}
