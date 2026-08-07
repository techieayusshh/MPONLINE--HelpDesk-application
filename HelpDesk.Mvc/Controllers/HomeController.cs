using HelpDesk.Mvc.Models;
using HelpDesk.Mvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Mvc.Controllers;

public class HomeController(ITicketService service) : Controller
{
    public async Task<IActionResult> Index()
    {
        var tickets = await service.GetAllTicketsAsync();
        return View(new DashboardViewModel
        {
            TotalTickets = tickets.Count,
            OpenTickets = tickets.Count(x => x.Status == "Open"),
            ClosedTickets = tickets.Count(x => x.Status == "Closed"),
            RecentTickets = tickets.Take(5).ToList()
        });
    }
}
