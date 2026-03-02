using BloodBank.Domain.Common;
using BloodBank.Domain.Entities;
using BloodBank.Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BloodBank.Infrastructure.Persistence;

public class ApplicationDbContext : IdentityDbContext<IdentityUser>
{
    private readonly IMediator _mediator;

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, IMediator mediator)
        : base(options)
    {
        _mediator = mediator;
    }

    public DbSet<Region> Regions => Set<Region>();
    public DbSet<Hospital> Hospitals => Set<Hospital>();
    public DbSet<BloodInventory> BloodInventories => Set<BloodInventory>();
    public DbSet<BloodUnit> BloodUnits => Set<BloodUnit>();
    public DbSet<BloodRequest> BloodRequests => Set<BloodRequest>();
    public DbSet<BloodExchangeOffer> BloodExchangeOffers => Set<BloodExchangeOffer>();
    public DbSet<BloodTransfer> BloodTransfers => Set<BloodTransfer>();
    public DbSet<Donor> Donors => Set<Donor>();
    public DbSet<DonationAppointment> DonationAppointments => Set<DonationAppointment>();
    public DbSet<DonationCamp> DonationCamps => Set<DonationCamp>();
    public DbSet<CampRegistration> CampRegistrations => Set<CampRegistration>();
    public DbSet<DonorAlert> DonorAlerts => Set<DonorAlert>();
    public DbSet<BloodCompatibility> BloodCompatibilities => Set<BloodCompatibility>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        builder.Entity<Region>().HasQueryFilter(e => !e.IsDeleted);
        builder.Entity<Hospital>().HasQueryFilter(e => !e.IsDeleted);
        builder.Entity<Donor>().HasQueryFilter(e => !e.IsDeleted);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await DispatchDomainEventsAsync(cancellationToken);
        return await base.SaveChangesAsync(cancellationToken);
    }

    private async Task DispatchDomainEventsAsync(CancellationToken cancellationToken)
    {
        var entities = ChangeTracker.Entries<BaseEntity>()
            .Where(e => e.Entity.DomainEvents.Any())
            .Select(e => e.Entity)
            .ToList();

        var domainEvents = entities.SelectMany(e => e.DomainEvents).ToList();
        entities.ForEach(e => e.ClearDomainEvents());

        foreach (var domainEvent in domainEvents)
            await _mediator.Publish(domainEvent, cancellationToken);
    }
}
