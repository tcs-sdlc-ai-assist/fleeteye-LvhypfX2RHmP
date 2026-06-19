using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FleetEye.Api.Models;

public enum VehicleEventType
{
    Idle,
    Speeding
}

public class VehicleEvent
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    public Guid VehicleId { get; set; }

    [Required]
    public Guid FleetId { get; set; }

    public VehicleEventType EventType { get; set; }

    public double Value { get; set; }

    public DateTime Ts { get; set; }

    // Navigation properties
    [ForeignKey(nameof(VehicleId))]
    public virtual Vehicle? Vehicle { get; set; }
}
