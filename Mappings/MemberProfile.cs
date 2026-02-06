using AutoMapper;
using Library_Management_System.DTOs.Member;
using Library_Management_System.Models;

namespace Library_Management_System.Mappings
{
    public class MemberProfile : Profile
    {
        public MemberProfile() 
        {
            CreateMap<MemberRegisterDto, Member>()
            .ForMember(d => d.IsActive,
                o => o.MapFrom(_ => true));

            CreateMap<Member, MemberReadDto>();
        }
    }
}
