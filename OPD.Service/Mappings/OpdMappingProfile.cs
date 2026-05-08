using AutoMapper;
using OPD.Domain.DTOs;
using OPD.Domain.Entities;

namespace OPD.Service.Mappings;

/// <summary>
/// Defines object-object mappings between domain entities and DTOs.
/// </summary>
public class OpdMappingProfile : Profile
{
    public OpdMappingProfile()
    {
        CreateMap<Doctor, DoctorDTO>().ReverseMap();

        CreateMap<User, UsersDTO>().ReverseMap();

        CreateMap<Patient, PatientDTO>().ReverseMap();

        CreateMap<Appointment, AppointmentDTO>().ReverseMap();

        CreateMap<Prescription, PrescriptionDTO>().ReverseMap();

        CreateMap<PrescriptionDetails, PrescriptionDetailsDTO>().ReverseMap();

        CreateMap<Medicine, MedicineDTO>().ReverseMap();

        CreateMap<Billing, BillingDTO>()
            .ForMember(dest => dest.BillId, opt => opt.MapFrom(src => src.BillingId))
            .ForMember(dest => dest.BillAmount, opt => opt.MapFrom(src => src.Amount))
            .ForMember(dest => dest.BillDate, opt => opt.MapFrom(src => src.BillingDate))
            .ForMember(
                dest => dest.DoctorId,
                opt => opt.MapFrom(src => src.Appointment != null ? src.Appointment.DoctorId : 0))
            .ForMember(dest => dest.PaidDate, opt => opt.MapFrom(src => src.PaidDate));

        CreateMap<BillingDTO, Billing>()
            .ForMember(dest => dest.BillingId, opt => opt.Ignore())
            .ForMember(dest => dest.Amount, opt => opt.MapFrom(src => src.BillAmount))
            .ForMember(dest => dest.BillingDate, opt => opt.MapFrom(src => src.BillDate))
            .ForMember(dest => dest.PaidDate, opt => opt.MapFrom(src => src.PaidDate))
            .ForMember(dest => dest.AppointmentId, opt => opt.Ignore())
            .ForMember(dest => dest.Patient, opt => opt.Ignore())
            .ForMember(dest => dest.Appointment, opt => opt.Ignore());
    }
}
