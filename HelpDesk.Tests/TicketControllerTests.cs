using HelpDesk.Api.Controllers;
using HelpDesk.Api.Models;
using HelpDesk.Api.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace HelpDesk.Tests;

public class TicketControllerTests
{
    private readonly Mock<ITicketRepository> _repository = new();
    private TicketController Controller => new(_repository.Object, NullLogger<TicketController>.Instance);
    private static Ticket Ticket() => new() { Id = 1, Title = "VPN", Description = "Offline", Priority = "High", Status = "Open", RaisedBy = "Asha", CreatedDate = DateTime.UtcNow };

    [Fact] public async Task GetAllTickets_ReturnsOkResult_WhenTicketsExist() { _repository.Setup(x => x.GetAllTicketsAsync()).ReturnsAsync([Ticket()]); Assert.IsType<OkObjectResult>((await Controller.GetAllTickets()).Result); }
    [Fact] public async Task GetTicketById_ReturnsOkResult_WhenTicketExists() { _repository.Setup(x => x.GetTicketByIdAsync(1)).ReturnsAsync(Ticket()); Assert.IsType<OkObjectResult>((await Controller.GetTicketById(1)).Result); }
    [Fact] public async Task GetTicketById_ReturnsNotFound_WhenTicketDoesNotExist() { _repository.Setup(x => x.GetTicketByIdAsync(1)).ReturnsAsync((Ticket?)null); Assert.IsType<NotFoundResult>((await Controller.GetTicketById(1)).Result); }
    [Fact] public async Task CreateTicket_ReturnsOkResult_WhenTicketIsCreatedSuccessfully() { _repository.Setup(x => x.CreateTicketAsync(It.IsAny<Ticket>())).ReturnsAsync(1); Assert.IsType<OkObjectResult>(await Controller.CreateTicket(Ticket())); }
    [Fact] public async Task CreateTicket_ReturnsBadRequest_WhenTicketIsNull() => Assert.IsType<BadRequestResult>(await Controller.CreateTicket(null));
    [Fact] public async Task GetTicketsByStatus_ReturnsOkResult_WhenMatchingTicketsExist() { _repository.Setup(x => x.GetTicketsByStatusAsync("Open")).ReturnsAsync([Ticket()]); Assert.IsType<OkObjectResult>((await Controller.GetTicketsByStatus("Open")).Result); }
}
