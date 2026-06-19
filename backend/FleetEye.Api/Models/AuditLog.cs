using System.ComponentModel.DataAnnotations;

namespace FleetEye.Api.Models;

public class AuditLog
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    public Guid UserId { get; set; }

    [Required]
    [StringLength(64)]
    public string Action { get; set; } = string.Empty;

    [Required]
    [StringLength(64)]
    public string Resource { get; set; } = string.Empty;

    public DateTime Timestamp { get; set; }

    [Required]
    public string Details { get; set; } = string.Empty;

    [Required]
    public Guid FleetId { get; set; }
}
