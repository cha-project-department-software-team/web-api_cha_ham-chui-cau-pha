using Backend.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Backend.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<DigitalSignal> DigitalSignals { get; set; }

    public DbSet<AnalogSignal> AnalogSignals { get; set; }

    public DbSet<ErrorLogs> ErrorLogs { get; set; }

    public DbSet<Status> StationStatus { get; set; }
    public DbSet<ErrorSystem> ErrorSystem { get; set; }
    public DbSet<User> Users { get; set; }

}