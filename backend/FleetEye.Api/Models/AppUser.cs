using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FleetEye.Api.Models;

public class AppUser
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    [StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    [Required]
    [StringLength(32)]
    public string Role { get; set; } = string.Empty;

    [Required]
    public Guid FleetId { get; set; }

    public DateTime CreatedAt { get; set; }

    // Navigation properties
    [ForeignKey(nameof(FleetId))]
    public virtual Fleet? Fleet { get; set; }
}
