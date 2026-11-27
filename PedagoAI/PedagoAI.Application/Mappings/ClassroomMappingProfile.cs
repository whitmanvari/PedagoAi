using AutoMapper;
using PedagoAI.Application.DTOs.Classrooms;
using PedagoAI.Entities.Classrooms;

namespace PedagoAI.Application.Mappings;

public class ClassroomMappingProfile : Profile
{
    public ClassroomMappingProfile()
    {
        CreateMap<Classroom, ClassroomSummaryDto>()
            .ForMember(
                dest => dest.TeacherName,
                opt => opt.MapFrom(src => src.Teacher != null
                    ? $"{src.Teacher.FirstName} {src.Teacher.LastName}".Trim()
                    : string.Empty))
            .ForMember(
                dest => dest.StudentCount,
                opt => opt.MapFrom(src => src.Members.Count(m => m.IsActive)));

        CreateMap<Classroom, ClassroomDetailDto>()
            .IncludeBase<Classroom, ClassroomSummaryDto>();

        CreateMap<ClassroomMember, ClassroomStudentDto>()
            .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.Student != null ? src.Student.FirstName : string.Empty))
            .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.Student != null ? src.Student.LastName : string.Empty))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Student != null ? (src.Student.Email ?? string.Empty) : string.Empty));
    }
}
