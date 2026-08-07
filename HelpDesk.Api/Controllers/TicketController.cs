using HelpDesk.Api.Models;
using HelpDesk.Api.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketController(ITicketRepository repository, ILogger<TicketController> logger) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<Ticket>>> GetAllTickets()
    {
        try { return Ok(await repository.GetAllTicketsAsync()); }
        catch (Exception ex) { return ProblemResult(ex); }
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Ticket>> GetTicketById(int id)
    {
        try { var ticket = await repository.GetTicketByIdAsync(id); return ticket is null ? NotFound() : Ok(ticket); }
        catch (Exception ex) { return ProblemResult(ex); }
    }

    [HttpPost]
    public async Task<IActionResult> CreateTicket([FromBody] Ticket? ticket)
    {
        if (ticket is null) return BadRequest();
        if (!ModelState.IsValid) return BadRequest(ModelState);
        try { ticket.Status = "Open"; ticket.CreatedDate = DateTime.UtcNow; await repository.CreateTicketAsync(ticket); return Ok(ticket); }
        catch (Exception ex) { return ProblemResult(ex); }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateTicket(int id, [FromBody] Ticket? ticket)
    {
        if (ticket is null || id != ticket.Id || !ModelState.IsValid) return BadRequest();
        try { if (await repository.GetTicketByIdAsync(id) is null) return NotFound(); await repository.UpdateTicketAsync(ticket); return Ok(ticket); }
        catch (Exception ex) { return ProblemResult(ex); }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteTicket(int id)
    {
        try { if (await repository.GetTicketByIdAsync(id) is null) return NotFound(); await repository.DeleteTicketAsync(id); return Ok(); }
        catch (Exception ex) { return ProblemResult(ex); }
    }

    [HttpGet("Status/{status}")]
    public async Task<ActionResult<List<Ticket>>> GetTicketsByStatus(string status)
    {
        if (status is not ("Open" or "In Progress" or "Closed")) return BadRequest();
        try { return Ok(await repository.GetTicketsByStatusAsync(status)); }
        catch (Exception ex) { return ProblemResult(ex); }
    }

    private ObjectResult ProblemResult(Exception exception)
    {
        logger.LogError(exception, "Ticket API request failed.");
        return new ObjectResult(null) { StatusCode = StatusCodes.Status500InternalServerError };
    }
}
