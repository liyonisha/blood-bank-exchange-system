using AutoMapper;
using BloodBank.Application.Common.Exceptions;
using BloodBank.Application.DTOs;
using BloodBank.Domain.Entities;
using BloodBank.Domain.Interfaces;
using MediatR;

namespace BloodBank.Application.Features.Donors.Queries;

public record GetDonorProfileQuery(string UserId) : IRequest<DonorDto>;
public record GetDonorHealthPassportQuery(string UserId) : IRequest<DonorHealthPassportDto>;

public record DonorHealthPassportDto(
    string DonorName,
    string BloodType,
    int TotalDonations,
    int DonorPoints,
    string Badge,
    IReadOnlyList<DonationSummaryDto> DonationHistory);

public record DonationSummaryDto(
    Guid AppointmentId,
    string HospitalName,
    DateTime DonatedAt,
    double? HemoglobinLevel,
    string? BloodPressure,
    int? UnitsCollected);

public class GetDonorProfileQueryHandler :
    IRequestHandler<GetDonorProfileQuery, DonorDto>,
    IRequestHandler<GetDonorHealthPassportQuery, DonorHealthPassportDto>
{
    private readonly IDonorRepository _donorRepo;
    private readonly IRepository<DonationAppointment> _appointmentRepo;
    private readonly IMapper _mapper;

    public GetDonorProfileQueryHandler(IDonorRepository donorRepo,
        IRepository<DonationAppointment> appointmentRepo, IMapper mapper)
    {
        _donorRepo = donorRepo;
        _appointmentRepo = appointmentRepo;
        _mapper = mapper;
    }

    public async Task<DonorDto> Handle(GetDonorProfileQuery request, CancellationToken cancellationToken)
    {
        var donor = await _donorRepo.GetByUserIdAsync(request.UserId, cancellationToken)
            ?? throw new NotFoundException(nameof(Donor), request.UserId);
        return _mapper.Map<DonorDto>(donor);
    }

    public async Task<DonorHealthPassportDto> Handle(GetDonorHealthPassportQuery request,
        CancellationToken cancellationToken)
    {
        var donor = await _donorRepo.GetByUserIdAsync(request.UserId, cancellationToken)
            ?? throw new NotFoundException(nameof(Donor), request.UserId);

        var appointments = await _appointmentRepo.FindAsync(
            a => a.DonorId == donor.Id && a.Status == Domain.Enums.AppointmentStatus.Completed,
            cancellationToken);

        var history = appointments.OrderByDescending(a => a.ScheduledAt)
            .Select(a => new DonationSummaryDto(
                a.Id,
                a.Hospital?.Name ?? "Unknown",
                a.ScheduledAt,
                a.HemoglobinLevel,
                a.BloodPressure,
                a.UnitsCollected))
            .ToList();

        return new DonorHealthPassportDto(
            donor.FullName,
            donor.BloodType.ToString(),
            donor.TotalDonations,
            donor.DonorPoints,
            donor.GetBadge(),
            history);
    }
}
