using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using EnvelopeTracker.Web.Domain;

namespace EnvelopeTracker.Web.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Driver> Drivers => Set<Driver>(); public DbSet<CashEnvelope> CashEnvelopes => Set<CashEnvelope>(); public DbSet<PrintEvent> PrintEvents => Set<PrintEvent>(); public DbSet<AuditEvent> AuditEvents => Set<AuditEvent>();
    protected override void OnModelCreating(ModelBuilder b) { base.OnModelCreating(b); b.Entity<Driver>().HasIndex(x=>x.BadgeNumber).IsUnique(); b.Entity<CashEnvelope>().HasIndex(x=>x.PublicReference).IsUnique(); b.Entity<CashEnvelope>().HasIndex(x=>new{x.DriverId,x.BusinessDate}).IsUnique(); b.Entity<CashEnvelope>().HasIndex(x=>new{x.Status,x.BusinessDate}); b.Entity<CashEnvelope>().Property(x=>x.Status).HasConversion<string>().HasMaxLength(20); b.Entity<CashEnvelope>().Property(x=>x.ConcurrencyToken).IsConcurrencyToken(); b.Entity<PrintEvent>().Property(x=>x.PrintedByType).HasConversion<string>().HasMaxLength(20); b.Entity<AuditEvent>().HasIndex(x=>new{x.EntityId,x.OccurredAtUtc}); b.Entity<Driver>().HasMany(x=>x.Envelopes).WithOne(x=>x.Driver).HasForeignKey(x=>x.DriverId).OnDelete(DeleteBehavior.Restrict); }
}
