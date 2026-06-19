using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FleetEye.Api.Models;

public class Driver
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    [StringLength(128)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(32)]
    public string Phone { get; set; } = string.Empty;

    [Required]
    [StringLength(64)]
    public string License { get; set; } = string.Empty;

    public Guid? CurrentVehicleId { get; set; }

    [Required]
    public Guid FleetId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    // Navigation properties
    [ForeignKey(nameof(FleetId))]
    public virtual Fleet? Fleet { get; set; }

    [ForeignKey(nameof(CurrentVehicleId))]
    public virtual Vehicle? CurrentVehicle { get; set; }
}
