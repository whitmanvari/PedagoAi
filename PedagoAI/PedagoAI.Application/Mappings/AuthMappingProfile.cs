using AutoMapper;
using PedagoAI.Application.DTOs.Auth;
using PedagoAI.Entities.Identity;

namespace PedagoAI.Application.Mappings;

public class AuthMappingProfile : Profile
{
    public AuthMappingProfile()
    {
        CreateMap<ApplicationUser, UserProfileDto>()
            .ForMember(dest => dest.Role, opt => opt.Ignore());
    }
}
