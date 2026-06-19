using System.ComponentModel.DataAnnotations;

namespace FleetEye.Api.Models;

public class UtilizationReport
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    public Guid FleetId { get; set; }

    public DateTime Date { get; set; }

    public int TotalTrips { get; set; }

    public int CompletedTrips { get; set; }

    public double UtilizationPercent { get; set; }

    public int IncidentCount { get; set; }

    public int IdleEvents { get; set; }

    public int SpeedingEvents { get; set; }

    public DateTime GeneratedAt { get; set; }
}
