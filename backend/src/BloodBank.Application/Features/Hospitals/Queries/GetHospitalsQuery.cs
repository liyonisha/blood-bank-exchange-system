using BloodBank.Application.Common.Models;
using BloodBank.Application.DTOs;
using MediatR;

namespace BloodBank.Application.Features.Hospitals.Queries;

public record GetHospitalsQuery(int PageNumber = 1, int PageSize = 20, string? City = null, bool? IsActive = null, string? Search = null)
    : IRequest<PagedResult<HospitalDto>>;

public record GetHospitalByIdQuery(Guid Id) : IRequest<HospitalDto>;
