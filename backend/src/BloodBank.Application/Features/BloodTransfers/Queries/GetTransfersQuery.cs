using BloodBank.Application.Common.Models;
using BloodBank.Application.DTOs;
using MediatR;

namespace BloodBank.Application.Features.BloodTransfers.Queries;

public record GetTransfersQuery(Guid? HospitalId = null, int PageNumber = 1, int PageSize = 20)
    : IRequest<PagedResult<BloodTransferDto>>;
