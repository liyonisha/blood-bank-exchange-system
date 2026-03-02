using BloodBank.Application.DTOs;
using MediatR;

namespace BloodBank.Application.Features.BloodInventory.Queries;

public record GetHospitalInventoryQuery(Guid HospitalId) : IRequest<IReadOnlyList<BloodInventoryDto>>;
