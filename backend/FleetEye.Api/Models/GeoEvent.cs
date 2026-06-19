using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FleetEye.Api.Models;

public enum GeoEventType
{
    Enter,
    Exit
}

public class GeoEvent
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    public Guid VehicleId { get; set; }

    [Required]
    public Guid GeofenceId { get; set; }

    [Required]
    public Guid FleetId { get; set; }

    public GeoEventType EventType { get; set; }

    public DateTime Ts { get; set; }

    // Navigation properties
    [ForeignKey(nameof(VehicleId))]
    public virtual Vehicle? Vehicle { get; set; }

    [ForeignKey(nameof(GeofenceId))]
    public virtual Geofence? Geofence { get; set; }
}
