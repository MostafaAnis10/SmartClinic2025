using AutoMapper;
using SmartClinic.Models;
using SmartClinic.View_Models;

namespace SmartClinic.Mapping
{
    public class MappingProfile :Profile
    {
        public MappingProfile()
        {
            CreateMap<Doctor, DoctorVM>().ReverseMap();
            CreateMap<Clinic, ClinicVM>().ReverseMap();
            CreateMap<Appointment, AppointmentVM>()
                 .ForMember(dest => dest.DoctorName, opt => opt.MapFrom(src => src.Doctor.FullName))
                 .ForMember(dest => dest.PatientName, opt => opt.MapFrom(src => src.Patient.FullName))
                 .ForMember(dest => dest.ClinicName, opt => opt.MapFrom(src => src.Clinic.Name));

            CreateMap<AppointmentVM, Appointment>()
            .ForMember(dest => dest.Doctor, opt => opt.Ignore())
            .ForMember(dest => dest.Patient, opt => opt.Ignore())
            .ForMember(dest => dest.Clinic, opt => opt.Ignore());

            CreateMap<Specialization, SpecializationVM>()
                .ForMember(dest => dest.ListDoctorNames, opt => opt.MapFrom(src => src.doctors));


            CreateMap<SpecializationVM, Specialization>()
            .ForMember(dest => dest.doctors, opt => opt.Ignore());

            CreateMap<Patient, PatienVM>().ReverseMap();



        }
    }
}
