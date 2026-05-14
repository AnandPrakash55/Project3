using System.ComponentModel.DataAnnotations;

namespace EMS.DAL.Models;

public class SessionInfo
{
    [Key]
    public Guid SessionId { get; set; } = Guid.NewGuid();

    [Required]
    public Guid EventId { get; set; }

    [Required]
    [StringLength(50, MinimumLength = 1)]
    public string SessionTitle { get; set; } = string.Empty;

    public Guid? SpeakerId { get; set; }

    public string? Description { get; set; }

    [Required]
    public DateTime SessionStart { get; set; }

    [Required]
    public DateTime SessionEnd { get; set; }

    [Url]
    public string? SessionUrl { get; set; }

    public EventDetails? Event { get; set; }
    public SpeakersDetails? Speaker { get; set; }
}
