using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FleetEye.Api.Models;

public enum VehicleStatus
{
    Idle,
    EnRoute,
    Delivering,
    Offline
}

public class Vehicle
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    [StringLength(32)]
    public string Plate { get; set; } = string.Empty;

    [Required]
    [StringLength(64)]
    public string Type { get; set; } = string.Empty;

    public double Odometer { get; set; }

    public VehicleStatus Status { get; set; }

    [Required]
    public Guid FleetId { get; set; }

    public Guid? LastPositionId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    // Navigation properties
    [ForeignKey(nameof(FleetId))]
    public virtual Fleet? Fleet { get; set; }

    public virtual ICollection<Trip> Trips { get; set; } = new List<Trip>();
}
