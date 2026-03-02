using AutoMapper;
using BloodBank.Application.Common.Exceptions;
using BloodBank.Application.DTOs;
using BloodBank.Domain.Entities;
using BloodBank.Domain.Interfaces;
using MediatR;

namespace BloodBank.Application.Features.BloodTransfers.Commands;

public class ConfirmCrossMatchCommandHandler : IRequestHandler<ConfirmCrossMatchCommand, BloodTransferDto>
{
    private readonly IRepository<BloodTransfer> _transferRepo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ConfirmCrossMatchCommandHandler(IRepository<BloodTransfer> transferRepo,
        IUnitOfWork unitOfWork, IMapper mapper)
    {
        _transferRepo = transferRepo;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<BloodTransferDto> Handle(ConfirmCrossMatchCommand request, CancellationToken cancellationToken)
    {
        var transfer = await _transferRepo.GetByIdAsync(request.TransferId, cancellationToken)
            ?? throw new NotFoundException(nameof(BloodTransfer), request.TransferId);

        if (transfer.ToHospitalId != request.HospitalId)
            throw new ForbiddenAccessException("Only the receiving hospital can confirm cross-match.");

        transfer.ConfirmCrossMatch();
        _transferRepo.Update(transfer);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<BloodTransferDto>(transfer);
    }
}
