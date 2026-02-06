using AutoMapper;
using Library_Management_System.DTOs.Copy;
using Library_Management_System.Models;

namespace Library_Management_System.Mappings
{
    public class CopyProfile:Profile
    {
        public CopyProfile()
        {
            CreateMap<CopyCreateDto, Copy>()
                .ForMember(d => d.Status,
                    o => o.MapFrom(_ => Status.Available));

            CreateMap<Copy, CopyReadDto>()
                .ForMember(d => d.Status,
                    o => o.MapFrom(s => s.Status.ToString()))
                .ForMember(d => d.BookTitle,
                    o => o.MapFrom(s => s.Book.Title));
        }
    }
}
