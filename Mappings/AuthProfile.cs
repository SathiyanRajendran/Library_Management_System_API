using AutoMapper;
using Library_Management_System.DTOs.Auth;
using Library_Management_System.Models;

namespace Library_Management_System.Mappings
{
    public class AuthProfile : Profile
    {
        public AuthProfile()
        {
            CreateMap<User, LoginResponseDto>()
                .ForMember(d => d.AccessToken, opt => opt.Ignore())
                .ForMember(d => d.ExpiresAt, opt => opt.Ignore());
        }
    }
}
