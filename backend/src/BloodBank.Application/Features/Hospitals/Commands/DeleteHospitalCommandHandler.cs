using BloodBank.Application.Common.Exceptions;
using BloodBank.Domain.Entities;
using BloodBank.Domain.Interfaces;
using MediatR;

namespace BloodBank.Application.Features.Hospitals.Commands;

public class DeleteHospitalCommandHandler : IRequestHandler<DeleteHospitalCommand>
{
    private readonly IRepository<Hospital> _hospitalRepo;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteHospitalCommandHandler(IRepository<Hospital> hospitalRepo, IUnitOfWork unitOfWork)
    {
        _hospitalRepo = hospitalRepo;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(DeleteHospitalCommand request, CancellationToken cancellationToken)
    {
        var hospital = await _hospitalRepo.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Hospital), request.Id);

        hospital.SoftDelete();
        _hospitalRepo.Update(hospital);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
