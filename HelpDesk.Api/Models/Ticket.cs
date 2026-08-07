using System.ComponentModel.DataAnnotations;

namespace HelpDesk.Api.Models;

public class Ticket
{
    public int Id { get; set; }
    [Required, StringLength(100)] public string Title { get; set; } = string.Empty;
    [Required, StringLength(1000)] public string Description { get; set; } = string.Empty;
    [Required, RegularExpression("^(Low|Medium|High)$")] public string Priority { get; set; } = string.Empty;
    [Required, RegularExpression("^(Open|In Progress|Closed)$")] public string Status { get; set; } = "Open";
    [Required, StringLength(100)] public string RaisedBy { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
}
