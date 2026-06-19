using Microsoft.EntityFrameworkCore;
using FleetEye.Api.Models;

namespace FleetEye.Api.Data;

public class FleetEyeDbContext : DbContext
{
    public FleetEyeDbContext(DbContextOptions<FleetEyeDbContext> options) : base(options) { }

    public DbSet<Fleet> Fleets { get; set; }
    public DbSet<AppUser> Users { get; set; }
    public DbSet<Vehicle> Vehicles { get; set; }
    public DbSet<Driver> Drivers { get; set; }
    public DbSet<Trip> Trips { get; set; }
    public DbSet<Position> Positions { get; set; }
    public DbSet<Geofence> Geofences { get; set; }
    public DbSet<GeoEvent> GeoEvents { get; set; }
    public DbSet<MaintenancePlan> MaintenancePlans { get; set; }
    public DbSet<ServiceRecord> ServiceRecords { get; set; }
    public DbSet<VehicleEvent> VehicleEvents { get; set; }
    public DbSet<RbacRole> RbacRoles { get; set; }
    public DbSet<RbacPermission> RbacPermissions { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }
    public DbSet<UtilizationReport> UtilizationReports { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ── Enum conversions (store as strings) ──────────────────────────
        modelBuilder.Entity<Vehicle>()
            .Property(v => v.Status)
            .HasConversion<string>();

        modelBuilder.Entity<Trip>()
            .Property(t => t.Status)
            .HasConversion<string>();

        modelBuilder.Entity<GeoEvent>()
            .Property(ge => ge.EventType)
            .HasConversion<string>();

        modelBuilder.Entity<VehicleEvent>()
            .Property(ve => ve.EventType)
            .HasConversion<string>();

        // ── Unique constraints ───────────────────────────────────────────
        modelBuilder.Entity<RbacPermission>()
            .HasIndex(rp => new { rp.RoleId, rp.Resource, rp.Action })
            .IsUnique();

        modelBuilder.Entity<UtilizationReport>()
            .HasIndex(ur => new { ur.FleetId, ur.Date })
            .IsUnique();

        modelBuilder.Entity<AppUser>()
            .HasIndex(u => u.Email)
            .IsUnique();

        // ── Indexes ─────────────────────────────────────────────────────
        modelBuilder.Entity<Position>()
            .HasIndex(p => new { p.VehicleId, p.Ts });

        modelBuilder.Entity<AuditLog>()
            .HasIndex(a => new { a.UserId, a.Action, a.Timestamp });

        modelBuilder.Entity<Vehicle>()
            .HasIndex(v => v.FleetId);

        modelBuilder.Entity<Trip>()
            .HasIndex(t => new { t.FleetId, t.Status });

        // ── Seed data ───────────────────────────────────────────────────

        // Pre-computed BCrypt hash for "Password123!" (cost factor 11)
        const string passwordHash = "$2a$11$K3rMZBqGFHDkQSU9KIbBp.6X5VoGpPz0YqJGxVAmhOkNSEVCOZyJu";

        // Fixed GUIDs for reproducibility
        var fleetId = new Guid("11111111-1111-1111-1111-111111111111");

        var dispatcherUserId = new Guid("22222222-2222-2222-2222-222222222222");
        var managerUserId = new Guid("33333333-3333-3333-3333-333333333333");
        var driverUserId = new Guid("44444444-4444-4444-4444-444444444444");

        var dispatcherRoleId = new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
        var managerRoleId = new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
        var driverRoleId = new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc");

        var vehicle1Id = new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd");
        var vehicle2Id = new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee");

        var driver1Id = new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff");
        var driver2Id = new Guid("00000000-0000-0000-0000-000000000001");

        var seedDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        // 1 Fleet
        modelBuilder.Entity<Fleet>().HasData(new Fleet
        {
            Id = fleetId,
            Name = "Demo Fleet",
            CreatedAt = seedDate,
            UpdatedAt = seedDate
        });

        // 3 AppUsers
        modelBuilder.Entity<AppUser>().HasData(
            new AppUser
            {
                Id = dispatcherUserId,
                Email = "dispatcher@fleeteye.com",
                PasswordHash = passwordHash,
                Role = "dispatcher",
                FleetId = fleetId,
                CreatedAt = seedDate
            },
            new AppUser
            {
                Id = managerUserId,
                Email = "manager@fleeteye.com",
                PasswordHash = passwordHash,
                Role = "manager",
                FleetId = fleetId,
                CreatedAt = seedDate
            },
            new AppUser
            {
                Id = driverUserId,
                Email = "driver@fleeteye.com",
                PasswordHash = passwordHash,
                Role = "driver",
                FleetId = fleetId,
                CreatedAt = seedDate
            }
        );

        // 3 RbacRoles
        modelBuilder.Entity<RbacRole>().HasData(
            new RbacRole
            {
                Id = dispatcherRoleId,
                Name = "dispatcher",
                Description = "Dispatcher role with trip and vehicle tracking permissions",
                CreatedAt = seedDate
            },
            new RbacRole
            {
                Id = managerRoleId,
                Name = "manager",
                Description = "Manager role with full fleet management permissions",
                CreatedAt = seedDate
            },
            new RbacRole
            {
                Id = driverRoleId,
                Name = "driver",
                Description = "Driver role with limited trip and position permissions",
                CreatedAt = seedDate
            }
        );

        // RbacPermissions — dispatcher
        var permIndex = 1;
        modelBuilder.Entity<RbacPermission>().HasData(
            // dispatcher permissions
            new RbacPermission
            {
                Id = new Guid($"10000000-0000-0000-0000-{permIndex++:D12}"),
                RoleId = dispatcherRoleId,
                Resource = "vehicles",
                Action = "read",
                Allowed = true,
                CreatedAt = seedDate
            },
            new RbacPermission
            {
                Id = new Guid($"10000000-0000-0000-0000-{permIndex++:D12}"),
                RoleId = dispatcherRoleId,
                Resource = "trips",
                Action = "read",
                Allowed = true,
                CreatedAt = seedDate
            },
            new RbacPermission
            {
                Id = new Guid($"10000000-0000-0000-0000-{permIndex++:D12}"),
                RoleId = dispatcherRoleId,
                Resource = "trips",
                Action = "write",
                Allowed = true,
                CreatedAt = seedDate
            },
            new RbacPermission
            {
                Id = new Guid($"10000000-0000-0000-0000-{permIndex++:D12}"),
                RoleId = dispatcherRoleId,
                Resource = "positions",
                Action = "read",
                Allowed = true,
                CreatedAt = seedDate
            },
            new RbacPermission
            {
                Id = new Guid($"10000000-0000-0000-0000-{permIndex++:D12}"),
                RoleId = dispatcherRoleId,
                Resource = "positions",
                Action = "write",
                Allowed = true,
                CreatedAt = seedDate
            },
            new RbacPermission
            {
                Id = new Guid($"10000000-0000-0000-0000-{permIndex++:D12}"),
                RoleId = dispatcherRoleId,
                Resource = "geofences",
                Action = "read",
                Allowed = true,
                CreatedAt = seedDate
            },
            new RbacPermission
            {
                Id = new Guid($"10000000-0000-0000-0000-{permIndex++:D12}"),
                RoleId = dispatcherRoleId,
                Resource = "drivers",
                Action = "read",
                Allowed = true,
                CreatedAt = seedDate
            },
            // manager permissions (all of dispatcher + extras)
            new RbacPermission
            {
                Id = new Guid($"10000000-0000-0000-0000-{permIndex++:D12}"),
                RoleId = managerRoleId,
                Resource = "vehicles",
                Action = "read",
                Allowed = true,
                CreatedAt = seedDate
            },
            new RbacPermission
            {
                Id = new Guid($"10000000-0000-0000-0000-{permIndex++:D12}"),
                RoleId = managerRoleId,
                Resource = "trips",
                Action = "read",
                Allowed = true,
                CreatedAt = seedDate
            },
            new RbacPermission
            {
                Id = new Guid($"10000000-0000-0000-0000-{permIndex++:D12}"),
                RoleId = managerRoleId,
                Resource = "trips",
                Action = "write",
                Allowed = true,
                CreatedAt = seedDate
            },
            new RbacPermission
            {
                Id = new Guid($"10000000-0000-0000-0000-{permIndex++:D12}"),
                RoleId = managerRoleId,
                Resource = "positions",
                Action = "read",
                Allowed = true,
                CreatedAt = seedDate
            },
            new RbacPermission
            {
                Id = new Guid($"10000000-0000-0000-0000-{permIndex++:D12}"),
                RoleId = managerRoleId,
                Resource = "positions",
                Action = "write",
                Allowed = true,
                CreatedAt = seedDate
            },
            new RbacPermission
            {
                Id = new Guid($"10000000-0000-0000-0000-{permIndex++:D12}"),
                RoleId = managerRoleId,
                Resource = "geofences",
                Action = "read",
                Allowed = true,
                CreatedAt = seedDate
            },
            new RbacPermission
            {
                Id = new Guid($"10000000-0000-0000-0000-{permIndex++:D12}"),
                RoleId = managerRoleId,
                Resource = "drivers",
                Action = "read",
                Allowed = true,
                CreatedAt = seedDate
            },
            new RbacPermission
            {
                Id = new Guid($"10000000-0000-0000-0000-{permIndex++:D12}"),
                RoleId = managerRoleId,
                Resource = "reports",
                Action = "read",
                Allowed = true,
                CreatedAt = seedDate
            },
            new RbacPermission
            {
                Id = new Guid($"10000000-0000-0000-0000-{permIndex++:D12}"),
                RoleId = managerRoleId,
                Resource = "maintenance",
                Action = "read",
                Allowed = true,
                CreatedAt = seedDate
            },
            new RbacPermission
            {
                Id = new Guid($"10000000-0000-0000-0000-{permIndex++:D12}"),
                RoleId = managerRoleId,
                Resource = "maintenance",
                Action = "write",
                Allowed = true,
                CreatedAt = seedDate
            },
            new RbacPermission
            {
                Id = new Guid($"10000000-0000-0000-0000-{permIndex++:D12}"),
                RoleId = managerRoleId,
                Resource = "audit",
                Action = "read",
                Allowed = true,
                CreatedAt = seedDate
            },
            new RbacPermission
            {
                Id = new Guid($"10000000-0000-0000-0000-{permIndex++:D12}"),
                RoleId = managerRoleId,
                Resource = "geofences",
                Action = "write",
                Allowed = true,
                CreatedAt = seedDate
            },
            new RbacPermission
            {
                Id = new Guid($"10000000-0000-0000-0000-{permIndex++:D12}"),
                RoleId = managerRoleId,
                Resource = "access",
                Action = "read",
                Allowed = true,
                CreatedAt = seedDate
            },
            // driver permissions
            new RbacPermission
            {
                Id = new Guid($"10000000-0000-0000-0000-{permIndex++:D12}"),
                RoleId = driverRoleId,
                Resource = "trips",
                Action = "read",
                Allowed = true,
                CreatedAt = seedDate
            },
            new RbacPermission
            {
                Id = new Guid($"10000000-0000-0000-0000-{permIndex++:D12}"),
                RoleId = driverRoleId,
                Resource = "positions",
                Action = "write",
                Allowed = true,
                CreatedAt = seedDate
            }
        );

        // 2 Vehicles
        modelBuilder.Entity<Vehicle>().HasData(
            new Vehicle
            {
                Id = vehicle1Id,
                Plate = "FL-001",
                Type = "Van",
                Odometer = 0,
                Status = VehicleStatus.Idle,
                FleetId = fleetId,
                CreatedAt = seedDate,
                UpdatedAt = seedDate
            },
            new Vehicle
            {
                Id = vehicle2Id,
                Plate = "FL-002",
                Type = "Truck",
                Odometer = 0,
                Status = VehicleStatus.Idle,
                FleetId = fleetId,
                CreatedAt = seedDate,
                UpdatedAt = seedDate
            }
        );

        // 2 Drivers
        modelBuilder.Entity<Driver>().HasData(
            new Driver
            {
                Id = driver1Id,
                Name = "Alice Johnson",
                Phone = "+1-555-0101",
                License = "DL-AJ-001",
                FleetId = fleetId,
                CreatedAt = seedDate,
                UpdatedAt = seedDate
            },
            new Driver
            {
                Id = driver2Id,
                Name = "Bob Smith",
                Phone = "+1-555-0102",
                License = "DL-BS-002",
                FleetId = fleetId,
                CreatedAt = seedDate,
                UpdatedAt = seedDate
            }
        );

        // ── Set DeleteBehavior.Restrict on ALL foreign keys ─────────────
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var fk in entityType.GetForeignKeys())
            {
                fk.DeleteBehavior = DeleteBehavior.Restrict;
            }
        }
    }
}
