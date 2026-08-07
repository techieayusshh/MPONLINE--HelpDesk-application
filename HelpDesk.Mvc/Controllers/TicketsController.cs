using HelpDesk.Mvc.Models;
using HelpDesk.Mvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Mvc.Controllers;

public class TicketsController(ITicketService service) : Controller
{
    public async Task<IActionResult> Index(string? status) => View(status is null ? await service.GetAllTicketsAsync() : await service.GetTicketsByStatusAsync(status));
    public async Task<IActionResult> Details(int id) => (await service.GetTicketByIdAsync(id)) is { } ticket ? View(ticket) : NotFound();
    public IActionResult Create() => View(new TicketViewModel());
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Create(TicketViewModel ticket) { ticket.Status = "Open"; if (!ModelState.IsValid) return View(ticket); return await service.CreateTicketAsync(ticket) ? RedirectToAction(nameof(Index)) : View(ticket); }
    public async Task<IActionResult> Edit(int id) => (await service.GetTicketByIdAsync(id)) is { } ticket ? View(ticket) : NotFound();
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Edit(int id, TicketViewModel ticket) { if (id != ticket.Id || !ModelState.IsValid) return View(ticket); return await service.UpdateTicketAsync(id, ticket) ? RedirectToAction(nameof(Index)) : View(ticket); }
    public async Task<IActionResult> Delete(int id) => (await service.GetTicketByIdAsync(id)) is { } ticket ? View(ticket) : NotFound();
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken] public async Task<IActionResult> DeleteConfirmed(int id) => await service.DeleteTicketAsync(id) ? RedirectToAction(nameof(Index)) : NotFound();
}
