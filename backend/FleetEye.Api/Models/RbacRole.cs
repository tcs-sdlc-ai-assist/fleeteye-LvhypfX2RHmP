using System.ComponentModel.DataAnnotations;

namespace FleetEye.Api.Models;

public class RbacRole
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    [StringLength(32)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    // Navigation properties
    public virtual ICollection<RbacPermission> Permissions { get; set; } = new List<RbacPermission>();
}
