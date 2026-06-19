using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FleetEye.Api.Models;

public class RbacPermission
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    public Guid RoleId { get; set; }

    [Required]
    [StringLength(32)]
    public string Resource { get; set; } = string.Empty;

    [Required]
    [StringLength(32)]
    public string Action { get; set; } = string.Empty;

    public bool Allowed { get; set; }

    public DateTime CreatedAt { get; set; }

    // Navigation properties
    [ForeignKey(nameof(RoleId))]
    public virtual RbacRole? Role { get; set; }
}
