using AutoMapper;
using LMS.Application.Contracts.Students;
using LMS.Application.Students.Commands.CreateStudent;
using LMS.Application.Students.Commands.Enroll;

namespace LMS.Application.Mapping;

public sealed class StudentsProfile : Profile
{
    public StudentsProfile()
    {
        CreateMap<EnrollRequest, EnrollCommand>();
        CreateMap<Guid, EnrollResponse>()
            .ForMember(dest => dest.EnrollmentId, opt => opt.MapFrom(src => src));
        
        CreateMap<CreateStudentRequest, CreateStudentCommand>();

       
        CreateMap<CreateStudentResult, CreateStudentResponse>();
        
    }
}