using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FleetEye.Api.Models;

public class Position
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    public Guid VehicleId { get; set; }

    [Required]
    public Guid FleetId { get; set; }

    [Required]
    [Range(-90.0, 90.0)]
    public double Lat { get; set; }

    [Required]
    [Range(-180.0, 180.0)]
    public double Lng { get; set; }

    [Required]
    [Range(0.0, double.MaxValue)]
    public double Speed { get; set; }

    [Required]
    [Range(0.0, 360.0)]
    public double Heading { get; set; }

    public DateTime Ts { get; set; }

    public DateTime CreatedAt { get; set; }

    // Navigation properties
    [ForeignKey(nameof(VehicleId))]
    public virtual Vehicle? Vehicle { get; set; }
}
