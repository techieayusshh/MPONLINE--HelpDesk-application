using System.ComponentModel.DataAnnotations;
using HelpDesk.Api.Models;

namespace HelpDesk.Tests;

public class TicketValidationTests
{
    [Fact]
    public void Ticket_WithAnInvalidPriority_FailsValidation()
    {
        var ticket = new Ticket { Title = "VPN", Description = "Offline", Priority = "Urgent", Status = "Open", RaisedBy = "Asha" };
        var results = new List<ValidationResult>();
        Assert.False(Validator.TryValidateObject(ticket, new ValidationContext(ticket), results, true));
    }
}
