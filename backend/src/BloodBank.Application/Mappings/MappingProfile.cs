using AutoMapper;
using BloodBank.Application.DTOs;
using BloodBank.Domain.Entities;

namespace BloodBank.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Hospital, HospitalDto>()
            .ForMember(d => d.RegionName, o => o.MapFrom(s => s.Region != null ? s.Region.Name : string.Empty));

        CreateMap<BloodInventory, BloodInventoryDto>()
            .ForMember(d => d.HospitalName, o => o.MapFrom(s => s.Hospital != null ? s.Hospital.Name : string.Empty))
            .ForMember(d => d.IsBelowThreshold, o => o.MapFrom(s => s.IsBelowThreshold()));

        CreateMap<BloodRequest, BloodRequestDto>()
            .ForMember(d => d.HospitalName, o => o.MapFrom(s => s.RequestingHospital != null ? s.RequestingHospital.Name : string.Empty));

        CreateMap<BloodExchangeOffer, BloodExchangeOfferDto>()
            .ForMember(d => d.OfferingHospitalName, o => o.MapFrom(s => s.OfferingHospital != null ? s.OfferingHospital.Name : string.Empty));

        CreateMap<BloodTransfer, BloodTransferDto>()
            .ForMember(d => d.FromHospitalName, o => o.MapFrom(s => s.FromHospital != null ? s.FromHospital.Name : string.Empty))
            .ForMember(d => d.ToHospitalName, o => o.MapFrom(s => s.ToHospital != null ? s.ToHospital.Name : string.Empty));

        CreateMap<BloodUnit, BloodUnitDto>();

        CreateMap<Donor, DonorDto>()
            .ForMember(d => d.Age, o => o.MapFrom(s => s.Age))
            .ForMember(d => d.Badge, o => o.MapFrom(s => s.GetBadge()))
            .ForMember(d => d.IsEligible, o => o.MapFrom(s => s.IsEligible));

        CreateMap<DonorAlert, DonorAlertDto>()
            .ForMember(d => d.HospitalName, o => o.MapFrom(s =>
                s.BloodRequest != null && s.BloodRequest.RequestingHospital != null
                    ? s.BloodRequest.RequestingHospital.Name : string.Empty))
            .ForMember(d => d.BloodType, o => o.MapFrom(s =>
                s.BloodRequest != null ? s.BloodRequest.BloodType : default))
            .ForMember(d => d.ComponentType, o => o.MapFrom(s =>
                s.BloodRequest != null ? s.BloodRequest.ComponentType : default))
            .ForMember(d => d.PriorityLevel, o => o.MapFrom(s =>
                s.BloodRequest != null ? s.BloodRequest.PriorityLevel : default));

        CreateMap<DonationAppointment, DonationAppointmentDto>()
            .ForMember(d => d.DonorName, o => o.MapFrom(s => s.Donor != null ? s.Donor.FullName : string.Empty))
            .ForMember(d => d.HospitalName, o => o.MapFrom(s => s.Hospital != null ? s.Hospital.Name : string.Empty));

        CreateMap<DonationCamp, DonationCampDto>()
            .ForMember(d => d.HospitalName, o => o.MapFrom(s => s.Hospital != null ? s.Hospital.Name : string.Empty))
            .ForMember(d => d.RegistrationCount, o => o.MapFrom(s => s.Registrations.Count));
    }
}
