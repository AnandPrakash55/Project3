using System.ComponentModel.DataAnnotations;

namespace EMS.DAL.Models;

public class ParticipantEventDetails
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [EmailAddress]
    public string ParticipantEmailId { get; set; } = string.Empty;

    [Required]
    public Guid EventId { get; set; }

    public bool IsAttended { get; set; }

    public UserInfo? Participant { get; set; }
    public EventDetails? Event { get; set; }
}
