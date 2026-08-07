using System.ComponentModel.DataAnnotations;

namespace HelpDesk.Mvc.Models;

public class TicketViewModel
{
    public int Id { get; set; }
    [Required] public string Title { get; set; } = string.Empty;
    [Required] public string Description { get; set; } = string.Empty;
    [Required] public string Priority { get; set; } = "Medium";
    public string Status { get; set; } = "Open";
    [Required] public string RaisedBy { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
}
