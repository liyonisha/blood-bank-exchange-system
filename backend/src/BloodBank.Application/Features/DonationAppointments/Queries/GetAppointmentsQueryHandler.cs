using AutoMapper;
using BloodBank.Application.Common.Exceptions;
using BloodBank.Application.DTOs;
using BloodBank.Domain.Entities;
using BloodBank.Domain.Interfaces;
using MediatR;

namespace BloodBank.Application.Features.DonationAppointments.Queries;

public record GetDonorAppointmentsQuery(string UserId) : IRequest<IReadOnlyList<DonationAppointmentDto>>;

public class GetDonorAppointmentsQueryHandler : IRequestHandler<GetDonorAppointmentsQuery, IReadOnlyList<DonationAppointmentDto>>
{
    private readonly IRepository<DonationAppointment> _appointmentRepo;
    private readonly IDonorRepository _donorRepo;
    private readonly IMapper _mapper;

    public GetDonorAppointmentsQueryHandler(IRepository<DonationAppointment> appointmentRepo,
        IDonorRepository donorRepo, IMapper mapper)
    {
        _appointmentRepo = appointmentRepo;
        _donorRepo = donorRepo;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<DonationAppointmentDto>> Handle(GetDonorAppointmentsQuery request,
        CancellationToken cancellationToken)
    {
        var donor = await _donorRepo.GetByUserIdAsync(request.UserId, cancellationToken)
            ?? throw new NotFoundException(nameof(Donor), request.UserId);

        var appointments = await _appointmentRepo.FindAsync(
            a => a.DonorId == donor.Id,
            cancellationToken,
            a => a.Hospital!);
        return _mapper.Map<IReadOnlyList<DonationAppointmentDto>>(
            appointments.OrderByDescending(a => a.ScheduledAt).ToList());
    }
}
