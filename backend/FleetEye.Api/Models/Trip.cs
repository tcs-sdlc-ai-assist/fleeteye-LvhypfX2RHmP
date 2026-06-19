using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FleetEye.Api.Models;

public enum TripStatus
{
    Assigned,
    Started,
    InProgress,
    Completed
}

public class Trip
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    public Guid VehicleId { get; set; }

    [Required]
    public Guid DriverId { get; set; }

    [Required]
    public Guid FleetId { get; set; }

    [Required]
    [StringLength(256)]
    public string Origin { get; set; } = string.Empty;

    [Required]
    [StringLength(256)]
    public string Destination { get; set; } = string.Empty;

    public TripStatus Status { get; set; }

    public DateTime? Eta { get; set; }

    public DateTime? StartedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    // Navigation properties
    [ForeignKey(nameof(VehicleId))]
    public virtual Vehicle? Vehicle { get; set; }

    [ForeignKey(nameof(DriverId))]
    public virtual Driver? Driver { get; set; }

    [ForeignKey(nameof(FleetId))]
    public virtual Fleet? Fleet { get; set; }
}
