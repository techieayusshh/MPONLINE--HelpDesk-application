using System.Net.Http.Json;
using HelpDesk.Mvc.Models;

namespace HelpDesk.Mvc.Services;

public class TicketService(HttpClient client) : ITicketService
{
    public async Task<IReadOnlyList<TicketViewModel>> GetAllTicketsAsync() => await client.GetFromJsonAsync<List<TicketViewModel>>("api/Ticket") ?? [];
    public async Task<TicketViewModel?> GetTicketByIdAsync(int id) => await client.GetFromJsonAsync<TicketViewModel>($"api/Ticket/{id}");
    public async Task<IReadOnlyList<TicketViewModel>> GetTicketsByStatusAsync(string status) => await client.GetFromJsonAsync<List<TicketViewModel>>($"api/Ticket/Status/{Uri.EscapeDataString(status)}") ?? [];
    public async Task<bool> CreateTicketAsync(TicketViewModel ticket) => (await client.PostAsJsonAsync("api/Ticket", ticket)).IsSuccessStatusCode;
    public async Task<bool> UpdateTicketAsync(int id, TicketViewModel ticket) => (await client.PutAsJsonAsync($"api/Ticket/{id}", ticket)).IsSuccessStatusCode;
    public async Task<bool> DeleteTicketAsync(int id) => (await client.DeleteAsync($"api/Ticket/{id}")).IsSuccessStatusCode;
}
