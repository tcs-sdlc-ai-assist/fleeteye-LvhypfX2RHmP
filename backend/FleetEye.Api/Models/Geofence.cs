using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FleetEye.Api.Models;

public class Geofence
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    [StringLength(128)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Polygon { get; set; } = string.Empty;

    [Required]
    public Guid FleetId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    // Navigation properties
    [ForeignKey(nameof(FleetId))]
    public virtual Fleet? Fleet { get; set; }
}
