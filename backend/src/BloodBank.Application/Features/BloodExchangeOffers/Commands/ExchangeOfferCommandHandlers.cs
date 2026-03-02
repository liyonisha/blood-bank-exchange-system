using AutoMapper;
using BloodBank.Application.Common.Exceptions;
using BloodBank.Application.DTOs;
using BloodBank.Domain.Entities;
using BloodBank.Domain.Interfaces;
using MediatR;
using DomainInventory = BloodBank.Domain.Entities.BloodInventory;

namespace BloodBank.Application.Features.BloodExchangeOffers.Commands;

public class SubmitExchangeOfferCommandHandler : IRequestHandler<SubmitExchangeOfferCommand, BloodExchangeOfferDto>
{
    private readonly IRepository<BloodExchangeOffer> _offerRepo;
    private readonly IBloodRequestRepository _requestRepo;
    private readonly IBloodInventoryRepository _inventoryRepo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public SubmitExchangeOfferCommandHandler(IRepository<BloodExchangeOffer> offerRepo,
        IBloodRequestRepository requestRepo, IBloodInventoryRepository inventoryRepo,
        IUnitOfWork unitOfWork, IMapper mapper)
    {
        _offerRepo = offerRepo;
        _requestRepo = requestRepo;
        _inventoryRepo = inventoryRepo;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<BloodExchangeOfferDto> Handle(SubmitExchangeOfferCommand request,
        CancellationToken cancellationToken)
    {
        var bloodRequest = await _requestRepo.GetByIdAsync(request.BloodRequestId, cancellationToken)
            ?? throw new NotFoundException(nameof(BloodRequest), request.BloodRequestId);

        if (!bloodRequest.IsActive())
            throw new ValidationException(new Dictionary<string, string[]>
            {
                { "Request", new[] { "Blood request is no longer active." } }
            });

        var inventory = await _inventoryRepo.GetByHospitalAndTypeAsync(
            request.OfferingHospitalId, bloodRequest.BloodType, bloodRequest.ComponentType, cancellationToken);

        if (inventory == null || inventory.QuantityUnits < request.UnitsOffered)
            throw new ValidationException(new Dictionary<string, string[]>
            {
                { "Units", new[] { "Insufficient inventory to fulfill this offer." } }
            });

        var offer = BloodExchangeOffer.Create(request.BloodRequestId, request.OfferingHospitalId, request.UnitsOffered);
        await _offerRepo.AddAsync(offer, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<BloodExchangeOfferDto>(offer);
    }
}

public class AcceptExchangeOfferCommandHandler : IRequestHandler<AcceptExchangeOfferCommand, BloodTransferDto>
{
    private readonly IRepository<BloodExchangeOffer> _offerRepo;
    private readonly IBloodRequestRepository _requestRepo;
    private readonly IBloodInventoryRepository _inventoryRepo;
    private readonly IRepository<BloodTransfer> _transferRepo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public AcceptExchangeOfferCommandHandler(IRepository<BloodExchangeOffer> offerRepo,
        IBloodRequestRepository requestRepo, IBloodInventoryRepository inventoryRepo,
        IRepository<BloodTransfer> transferRepo, IUnitOfWork unitOfWork, IMapper mapper)
    {
        _offerRepo = offerRepo;
        _requestRepo = requestRepo;
        _inventoryRepo = inventoryRepo;
        _transferRepo = transferRepo;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<BloodTransferDto> Handle(AcceptExchangeOfferCommand request, CancellationToken cancellationToken)
    {
        var offer = await _offerRepo.GetByIdAsync(request.OfferId, cancellationToken)
            ?? throw new NotFoundException(nameof(BloodExchangeOffer), request.OfferId);

        var bloodRequest = await _requestRepo.GetByIdAsync(offer.BloodRequestId, cancellationToken)
            ?? throw new NotFoundException(nameof(BloodRequest), offer.BloodRequestId);

        if (bloodRequest.RequestingHospitalId != request.AcceptingHospitalId)
            throw new ForbiddenAccessException("Only the requesting hospital can accept offers.");

        var fromInventory = await _inventoryRepo.GetByHospitalAndTypeAsync(
            offer.OfferingHospitalId, bloodRequest.BloodType, bloodRequest.ComponentType, cancellationToken)
            ?? throw new ValidationException(new Dictionary<string, string[]>
            {
                { "Inventory", new[] { "Offering hospital no longer has sufficient inventory." } }
            });

        if (!fromInventory.DeductUnits(offer.UnitsOffered))
            throw new ValidationException(new Dictionary<string, string[]>
            {
                { "Units", new[] { "Insufficient units at offering hospital." } }
            });

        var toInventory = await _inventoryRepo.GetByHospitalAndTypeAsync(
            bloodRequest.RequestingHospitalId, bloodRequest.BloodType, bloodRequest.ComponentType, cancellationToken);

        if (toInventory == null)
        {
            toInventory = DomainInventory.Create(bloodRequest.RequestingHospitalId,
                bloodRequest.BloodType, bloodRequest.ComponentType, 10);
            await _inventoryRepo.AddAsync(toInventory, cancellationToken);
        }

        toInventory.AddUnits(offer.UnitsOffered);
        bloodRequest.AddFulfilledUnits(offer.UnitsOffered);
        offer.Accept();

        var transfer = BloodTransfer.Create(offer.OfferingHospitalId, bloodRequest.RequestingHospitalId,
            offer.Id, bloodRequest.BloodType, bloodRequest.ComponentType, offer.UnitsOffered);

        await _transferRepo.AddAsync(transfer, cancellationToken);
        _offerRepo.Update(offer);
        _requestRepo.Update(bloodRequest);
        _inventoryRepo.Update(fromInventory);
        _inventoryRepo.Update(toInventory);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<BloodTransferDto>(transfer);
    }
}

public class RejectExchangeOfferCommandHandler : IRequestHandler<RejectExchangeOfferCommand>
{
    private readonly IRepository<BloodExchangeOffer> _offerRepo;
    private readonly IBloodRequestRepository _requestRepo;
    private readonly IUnitOfWork _unitOfWork;

    public RejectExchangeOfferCommandHandler(IRepository<BloodExchangeOffer> offerRepo,
        IBloodRequestRepository requestRepo, IUnitOfWork unitOfWork)
    {
        _offerRepo = offerRepo;
        _requestRepo = requestRepo;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(RejectExchangeOfferCommand request, CancellationToken cancellationToken)
    {
        var offer = await _offerRepo.GetByIdAsync(request.OfferId, cancellationToken)
            ?? throw new NotFoundException(nameof(BloodExchangeOffer), request.OfferId);

        var bloodRequest = await _requestRepo.GetByIdAsync(offer.BloodRequestId, cancellationToken)
            ?? throw new NotFoundException(nameof(BloodRequest), offer.BloodRequestId);

        if (bloodRequest.RequestingHospitalId != request.RejectingHospitalId)
            throw new ForbiddenAccessException("Only the requesting hospital can reject offers.");

        offer.Reject();
        _offerRepo.Update(offer);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
