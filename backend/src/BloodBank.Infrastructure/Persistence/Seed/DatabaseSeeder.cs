using BloodBank.Domain.Entities;
using BloodBank.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BloodBank.Infrastructure.Persistence.Seed;

public class DatabaseSeeder
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly ILogger<DatabaseSeeder> _logger;
    private readonly Random _rng = new(42);

    public DatabaseSeeder(ApplicationDbContext context, UserManager<IdentityUser> userManager,
        RoleManager<IdentityRole> roleManager, ILogger<DatabaseSeeder> logger)
    {
        _context = context;
        _userManager = userManager;
        _roleManager = roleManager;
        _logger = logger;
    }

    public async Task SeedAsync()
    {
        await _context.Database.MigrateAsync();

        await SeedRolesAsync();
        await SeedBloodCompatibilityAsync();
        await SeedSuperAdminAsync();
        await SeedSampleDataAsync();
    }

    // ─── Roles ────────────────────────────────────────────────────────────────
    private async Task SeedRolesAsync()
    {
        var roles = new[] { "SuperAdmin", "HospitalAdmin", "Doctor", "Donor" };
        foreach (var role in roles)
        {
            if (!await _roleManager.RoleExistsAsync(role))
            {
                await _roleManager.CreateAsync(new IdentityRole(role));
                _logger.LogInformation("Created role: {Role}", role);
            }
        }
    }

    // ─── Blood Compatibility Matrix ───────────────────────────────────────────
    private async Task SeedBloodCompatibilityAsync()
    {
        if (await _context.BloodCompatibilities.AnyAsync()) return;

        var matrix = new Dictionary<BloodType, BloodType[]>
        {
            [BloodType.ONegative]  = Enum.GetValues<BloodType>(),
            [BloodType.OPositive]  = new[] { BloodType.OPositive, BloodType.APositive, BloodType.BPositive, BloodType.ABPositive },
            [BloodType.ANegative]  = new[] { BloodType.ANegative, BloodType.APositive, BloodType.ABNegative, BloodType.ABPositive },
            [BloodType.APositive]  = new[] { BloodType.APositive, BloodType.ABPositive },
            [BloodType.BNegative]  = new[] { BloodType.BNegative, BloodType.BPositive, BloodType.ABNegative, BloodType.ABPositive },
            [BloodType.BPositive]  = new[] { BloodType.BPositive, BloodType.ABPositive },
            [BloodType.ABNegative] = new[] { BloodType.ABNegative, BloodType.ABPositive },
            [BloodType.ABPositive] = new[] { BloodType.ABPositive },
        };

        var entries = new List<BloodCompatibility>();
        foreach (var donor in Enum.GetValues<BloodType>())
            foreach (var recipient in Enum.GetValues<BloodType>())
                entries.Add(BloodCompatibility.Create(donor, recipient,
                    matrix.ContainsKey(donor) && matrix[donor].Contains(recipient)));

        await _context.BloodCompatibilities.AddRangeAsync(entries);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Seeded {Count} blood compatibility records.", entries.Count);
    }

    // ─── SuperAdmin ───────────────────────────────────────────────────────────
    private async Task SeedSuperAdminAsync()
    {
        const string email = "superadmin@bloodbank.com";
        if (await _userManager.FindByEmailAsync(email) != null) return;

        var user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
        var result = await _userManager.CreateAsync(user, "SuperAdmin@123!");
        if (result.Succeeded)
        {
            await _userManager.AddToRoleAsync(user, "SuperAdmin");
            _logger.LogInformation("SuperAdmin seeded: {Email}", email);
        }
    }

    // ─── All Sample Data ──────────────────────────────────────────────────────
    private async Task SeedSampleDataAsync()
    {
        if (await _context.Regions.AnyAsync()) return;

        _logger.LogInformation("Seeding sample data for all modules...");

        // 1. Regions
        var regions = await SeedRegionsAsync();

        // 2. Hospitals + HospitalAdmin users
        var hospitals = await SeedHospitalsAsync(regions);

        // 3. Donors
        var donors = await SeedDonorsAsync();

        // 4. Blood Inventory for each hospital
        await SeedInventoryAsync(hospitals);

        // 5. Blood Requests
        var requests = await SeedBloodRequestsAsync(hospitals);

        // 6. Exchange Offers
        var offers = await SeedExchangeOffersAsync(requests, hospitals);

        // 7. Blood Transfers
        await SeedBloodTransfersAsync(offers, hospitals);

        // 8. Donation Camps
        var camps = await SeedDonationCampsAsync(hospitals);

        // 9. Camp Registrations
        await SeedCampRegistrationsAsync(camps, donors);

        // 10. Donation Appointments
        await SeedDonationAppointmentsAsync(donors, hospitals, requests);

        // 11. Donor Alerts
        await SeedDonorAlertsAsync(donors, requests);

        // 12. Audit Logs
        await SeedAuditLogsAsync(hospitals);

        _logger.LogInformation("All sample data seeded successfully.");
    }

    // ─── 1. Regions ───────────────────────────────────────────────────────────
    private async Task<List<Region>> SeedRegionsAsync()
    {
        var regions = new List<Region>
        {
            Region.Create("North Region",    "Northern hospitals network"),
            Region.Create("South Region",    "Southern hospitals network"),
            Region.Create("East Region",     "Eastern hospitals network"),
            Region.Create("West Region",     "Western hospitals network"),
            Region.Create("Central Region",  "Central hospitals network"),
        };

        await _context.Regions.AddRangeAsync(regions);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Seeded {Count} regions.", regions.Count);
        return regions;
    }

    // ─── 2. Hospitals ─────────────────────────────────────────────────────────
    private async Task<List<Hospital>> SeedHospitalsAsync(List<Region> regions)
    {
        var hospitalData = new[]
        {
            ("City General Hospital",      "123 Main St",          "Cityville",    0,  40.7128, -74.0060, "city@hospital.com",     "+1-555-0001"),
            ("Metro Medical Center",       "456 Metro Ave",        "Metrotown",    0,  40.7580, -73.9855, "metro@hospital.com",    "+1-555-0002"),
            ("Sunrise Health Institute",   "789 Sunrise Blvd",     "Sunburgh",     1,  34.0522, -118.2437,"sunrise@hospital.com",  "+1-555-0003"),
            ("Valley Care Hospital",       "321 Valley Rd",        "Valleyview",   1,  34.1478, -118.1445,"valley@hospital.com",   "+1-555-0004"),
            ("East Side Medical",          "654 East Ave",         "Eastport",     2,  41.8781, -87.6298, "east@hospital.com",     "+1-555-0005"),
            ("Westgate Hospital",          "987 West Gate Dr",     "Westfield",    3,  37.7749, -122.4194,"westgate@hospital.com", "+1-555-0006"),
        };

        var hospitals = new List<Hospital>();
        foreach (var (name, address, city, regionIdx, lat, lng, email, phone) in hospitalData)
        {
            var h = Hospital.Create(name, address, city, regions[regionIdx].Id, lat, lng, email, phone);
            hospitals.Add(h);
        }

        await _context.Hospitals.AddRangeAsync(hospitals);
        await _context.SaveChangesAsync();

        // Create HospitalAdmin accounts for first 3 hospitals
        var adminAccounts = new[]
        {
            ("admin.city@bloodbank.com",    "HospAdmin@123!", hospitals[0].Id),
            ("admin.metro@bloodbank.com",   "HospAdmin@123!", hospitals[1].Id),
            ("admin.sunrise@bloodbank.com", "HospAdmin@123!", hospitals[2].Id),
        };

        foreach (var (email, pw, _) in adminAccounts)
        {
            if (await _userManager.FindByEmailAsync(email) != null) continue;
            var user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
            var result = await _userManager.CreateAsync(user, pw);
            if (result.Succeeded)
                await _userManager.AddToRoleAsync(user, "HospitalAdmin");
        }

        _logger.LogInformation("Seeded {Count} hospitals.", hospitals.Count);
        return hospitals;
    }

    // ─── 3. Donors ────────────────────────────────────────────────────────────
    private async Task<List<Donor>> SeedDonorsAsync()
    {
        var donorData = new[]
        {
            ("James Wilson",    BloodType.OPositive,  new DateTime(1990, 3, 15),  75.0, "+1-555-1001", 40.7128, -74.0060),
            ("Sarah Johnson",   BloodType.ANegative,  new DateTime(1985, 7, 22),  62.0, "+1-555-1002", 40.7580, -73.9855),
            ("Michael Brown",   BloodType.BPositive,  new DateTime(1992, 11, 5),  80.0, "+1-555-1003", 34.0522, -118.2437),
            ("Emily Davis",     BloodType.ABPositive, new DateTime(1988, 2, 28),  58.0, "+1-555-1004", 34.1478, -118.1445),
            ("Robert Garcia",   BloodType.ONegative,  new DateTime(1995, 6, 10),  70.0, "+1-555-1005", 41.8781, -87.6298),
            ("Jennifer Lee",    BloodType.APositive,  new DateTime(1993, 9, 17),  55.0, "+1-555-1006", 37.7749, -122.4194),
            ("William Martinez",BloodType.BNegative,  new DateTime(1987, 4, 30),  85.0, "+1-555-1007", 40.6892, -74.0445),
            ("Ashley Thompson", BloodType.ABNegative, new DateTime(1991, 12, 8),  60.0, "+1-555-1008", 40.7282, -73.7949),
            ("David Anderson",  BloodType.OPositive,  new DateTime(1983, 8, 25),  90.0, "+1-555-1009", 34.0195, -118.4912),
            ("Lisa White",      BloodType.APositive,  new DateTime(1996, 1, 14),  52.0, "+1-555-1010", 41.8827, -87.6233),
            ("Christopher Harris", BloodType.BPositive, new DateTime(1989, 5, 3), 78.0, "+1-555-1011", 37.8044, -122.2712),
            ("Amanda Clark",    BloodType.ONegative,  new DateTime(1994, 10, 19), 57.0, "+1-555-1012", 40.7580, -73.9855),
        };

        var donors = new List<Donor>();
        var emails = new List<string>();

        for (int i = 0; i < donorData.Length; i++)
        {
            var (name, blood, dob, weight, phone, lat, lng) = donorData[i];
            var email = $"donor{i + 1}@bloodbank.com";

            // Create Identity user
            if (await _userManager.FindByEmailAsync(email) == null)
            {
                var user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
                var result = await _userManager.CreateAsync(user, "Donor@123!");
                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, "Donor");
                    var userId = (await _userManager.FindByEmailAsync(email))!.Id;
                    var donor = Donor.Create(userId, name, blood, dob, weight, phone, lat, lng);
                    donors.Add(donor);
                }
            }
        }

        await _context.Donors.AddRangeAsync(donors);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Seeded {Count} donors.", donors.Count);
        return donors;
    }

    // ─── 4. Blood Inventory ───────────────────────────────────────────────────
    private async Task SeedInventoryAsync(List<Hospital> hospitals)
    {
        var bloodTypes  = Enum.GetValues<BloodType>();
        var components  = Enum.GetValues<ComponentType>();

        foreach (var hospital in hospitals)
        {
            foreach (var bloodType in bloodTypes)
            {
                foreach (var component in components)
                {
                    var units = _rng.Next(0, 40);
                    var threshold = 10;
                    var inventory = BloodInventory.Create(hospital.Id, bloodType, component, threshold);
                    if (units > 0) inventory.AddUnits(units);
                    await _context.BloodInventories.AddAsync(inventory);
                }
            }
        }

        await _context.SaveChangesAsync();
        _logger.LogInformation("Seeded inventory for {Count} hospitals.", hospitals.Count);
    }

    // ─── 5. Blood Requests ────────────────────────────────────────────────────
    private async Task<List<BloodRequest>> SeedBloodRequestsAsync(List<Hospital> hospitals)
    {
        var requestData = new[]
        {
            (0, BloodType.OPositive,  ComponentType.WholeBlood,    5,  PriorityLevel.Critical),
            (0, BloodType.ANegative,  ComponentType.Platelets,     3,  PriorityLevel.Critical),
            (1, BloodType.BPositive,  ComponentType.RedBloodCells, 8,  PriorityLevel.Urgent),
            (1, BloodType.ABPositive, ComponentType.Plasma,        4,  PriorityLevel.Normal),
            (2, BloodType.ONegative,  ComponentType.WholeBlood,    10, PriorityLevel.Critical),
            (2, BloodType.APositive,  ComponentType.Platelets,     6,  PriorityLevel.Critical),
            (3, BloodType.BNegative,  ComponentType.RedBloodCells, 2,  PriorityLevel.Urgent),
            (3, BloodType.ABNegative, ComponentType.Plasma,        5,  PriorityLevel.Normal),
            (4, BloodType.OPositive,  ComponentType.WholeBlood,    7,  PriorityLevel.Critical),
            (5, BloodType.APositive,  ComponentType.Platelets,     3,  PriorityLevel.Critical),
        };

        var requests = new List<BloodRequest>();
        foreach (var (hIdx, blood, comp, units, priority) in requestData)
        {
            var req = BloodRequest.Create(hospitals[hIdx].Id, blood, comp, units, priority);
            requests.Add(req);
        }

        await _context.BloodRequests.AddRangeAsync(requests);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Seeded {Count} blood requests.", requests.Count);
        return requests;
    }

    // ─── 6. Exchange Offers ───────────────────────────────────────────────────
    private async Task<List<BloodExchangeOffer>> SeedExchangeOffersAsync(
        List<BloodRequest> requests, List<Hospital> hospitals)
    {
        var offers = new List<BloodExchangeOffer>();

        // Hospital 1 offers to fulfill requests from Hospital 0
        offers.Add(BloodExchangeOffer.Create(requests[0].Id, hospitals[1].Id, 5));
        offers.Add(BloodExchangeOffer.Create(requests[1].Id, hospitals[2].Id, 3));

        // Hospital 0 offers to fulfill requests from Hospital 1
        offers.Add(BloodExchangeOffer.Create(requests[2].Id, hospitals[0].Id, 8));
        offers.Add(BloodExchangeOffer.Create(requests[3].Id, hospitals[3].Id, 4));

        // Cross-hospital offers
        offers.Add(BloodExchangeOffer.Create(requests[4].Id, hospitals[5].Id, 10));
        offers.Add(BloodExchangeOffer.Create(requests[5].Id, hospitals[4].Id, 6));

        // Accept some, reject some, leave some pending
        offers[0].Accept();
        offers[1].Accept();
        offers[2].Reject();
        // offers[3..5] remain Pending

        await _context.BloodExchangeOffers.AddRangeAsync(offers);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Seeded {Count} exchange offers.", offers.Count);
        return offers;
    }

    // ─── 7. Blood Transfers ───────────────────────────────────────────────────
    private async Task SeedBloodTransfersAsync(
        List<BloodExchangeOffer> offers, List<Hospital> hospitals)
    {
        // Only create transfers for accepted offers
        var transfers = new List<BloodTransfer>();

        var t1 = BloodTransfer.Create(
            hospitals[1].Id, hospitals[0].Id, offers[0].Id,
            BloodType.OPositive, ComponentType.WholeBlood, 5);
        transfers.Add(t1);

        var t2 = BloodTransfer.Create(
            hospitals[2].Id, hospitals[0].Id, offers[1].Id,
            BloodType.ANegative, ComponentType.Platelets, 3);
        transfers.Add(t2);

        await _context.BloodTransfers.AddRangeAsync(transfers);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Seeded {Count} blood transfers.", transfers.Count);
    }

    // ─── 8. Donation Camps ────────────────────────────────────────────────────
    private async Task<List<DonationCamp>> SeedDonationCampsAsync(List<Hospital> hospitals)
    {
        var campData = new[]
        {
            (0, "World Blood Donor Day Drive",  "City Hall Plaza",          40.7128, -74.0060, 14, 100),
            (0, "Emergency Blood Drive",        "City General Main Lobby",  40.7128, -74.0060, 7,  50),
            (1, "Community Health Fair",        "Metro Park Center",        40.7580, -73.9855, 30, 200),
            (1, "University Campus Drive",      "Metro University",         40.7480, -73.9755, 21, 80),
            (2, "Summer Blood Drive",           "Sunrise Hospital Atrium",  34.0522, -118.2437,60, 150),
            (3, "Valley Donor Marathon",        "Valley Community Center",  34.1478, -118.1445,10, 120),
        };

        var camps = new List<DonationCamp>();
        foreach (var (hIdx, title, location, lat, lng, daysFromNow, target) in campData)
        {
            var eventDate = DateTime.UtcNow.AddDays(daysFromNow);
            var camp = DonationCamp.Create(hospitals[hIdx].Id, title, location, lat, lng, eventDate, target);
            camps.Add(camp);
        }

        await _context.DonationCamps.AddRangeAsync(camps);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Seeded {Count} donation camps.", camps.Count);
        return camps;
    }

    // ─── 9. Camp Registrations ────────────────────────────────────────────────
    private async Task SeedCampRegistrationsAsync(List<DonationCamp> camps, List<Donor> donors)
    {
        if (!donors.Any()) return;

        var registrations = new List<CampRegistration>();

        // Register first few donors to first few camps
        for (int i = 0; i < Math.Min(4, donors.Count); i++)
        {
            var reg = CampRegistration.Create(
                camps[i % camps.Count].Id,
                donors[i].FullName,
                $"donor{i + 1}@bloodbank.com",
                donors[i].Id);
            registrations.Add(reg);
        }

        // Register a few anonymous walk-ins
        registrations.Add(CampRegistration.Create(camps[0].Id, "Walk-in Donor 1", "walkin1@example.com"));
        registrations.Add(CampRegistration.Create(camps[0].Id, "Walk-in Donor 2", "walkin2@example.com"));
        registrations.Add(CampRegistration.Create(camps[1].Id, "Walk-in Donor 3", "walkin3@example.com"));

        await _context.CampRegistrations.AddRangeAsync(registrations);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Seeded {Count} camp registrations.", registrations.Count);
    }

    // ─── 10. Donation Appointments ────────────────────────────────────────────
    private async Task SeedDonationAppointmentsAsync(
        List<Donor> donors, List<Hospital> hospitals, List<BloodRequest> requests)
    {
        if (!donors.Any()) return;

        var appointments = new List<DonationAppointment>();

        for (int i = 0; i < Math.Min(6, donors.Count); i++)
        {
            var scheduledAt = DateTime.UtcNow.AddDays(_rng.Next(1, 14));
            var appt = DonationAppointment.Create(
                donors[i].Id,
                hospitals[i % hospitals.Count].Id,
                scheduledAt,
                requests[i % requests.Count].Id);
            appointments.Add(appt);
        }

        await _context.DonationAppointments.AddRangeAsync(appointments);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Seeded {Count} donation appointments.", appointments.Count);
    }

    // ─── 11. Donor Alerts ─────────────────────────────────────────────────────
    private async Task SeedDonorAlertsAsync(List<Donor> donors, List<BloodRequest> requests)
    {
        if (!donors.Any()) return;

        var alerts = new List<DonorAlert>();
        var channels = new[] { NotificationChannel.Email, NotificationChannel.SMS, NotificationChannel.Push };

        for (int i = 0; i < Math.Min(8, donors.Count); i++)
        {
            var alert = DonorAlert.Create(
                donors[i].Id,
                requests[i % requests.Count].Id,
                channels[i % channels.Length]);
            alerts.Add(alert);
        }

        await _context.DonorAlerts.AddRangeAsync(alerts);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Seeded {Count} donor alerts.", alerts.Count);
    }

    // ─── 12. Audit Logs ───────────────────────────────────────────────────────
    private async Task SeedAuditLogsAsync(List<Hospital> hospitals)
    {
        var logs = new List<AuditLog>
        {
            AuditLog.Create(null, "Created",  "Hospital",     hospitals[0].Id, null,                         $"{{\"Name\":\"{hospitals[0].Name}\"}}", "127.0.0.1"),
            AuditLog.Create(null, "Created",  "Hospital",     hospitals[1].Id, null,                         $"{{\"Name\":\"{hospitals[1].Name}\"}}", "127.0.0.1"),
            AuditLog.Create(null, "Created",  "Hospital",     hospitals[2].Id, null,                         $"{{\"Name\":\"{hospitals[2].Name}\"}}", "127.0.0.1"),
            AuditLog.Create(null, "Updated",  "BloodRequest", hospitals[0].Id, "{\"Status\":\"Pending\"}",   "{\"Status\":\"Approved\"}",              "127.0.0.1"),
            AuditLog.Create(null, "Created",  "BloodTransfer",hospitals[1].Id, null,                         "{\"Units\":5}",                          "127.0.0.1"),
            AuditLog.Create(null, "Login",    "User",         Guid.NewGuid(),  null,                         "{\"Email\":\"superadmin@bloodbank.com\"}","127.0.0.1"),
        };

        await _context.AuditLogs.AddRangeAsync(logs);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Seeded {Count} audit logs.", logs.Count);
    }
}
