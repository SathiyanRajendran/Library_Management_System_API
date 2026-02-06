using AutoMapper;
using Library_Management_System.DTOs.Loan;
using Library_Management_System.Models;

namespace Library_Management_System.Mappings
{
    public class LoanProfile : Profile
    {
        public LoanProfile()
        {
            CreateMap<LoanCreateDto, Loan>()
            .ForMember(d => d.BorrowDate,
                o => o.MapFrom(_ => DateTime.UtcNow))
            .ForMember(d => d.DueDate,
                o => o.MapFrom(_ => DateTime.UtcNow.AddDays(14)));

            CreateMap<Loan, LoanReadDto>()
                .ForMember(d => d.MemberName,
                    o => o.MapFrom(s => s.Member.FullName))
                .ForMember(d => d.BookTitle,
                    o => o.MapFrom(s => s.Copy.Book.Title))
                .ForMember(d => d.Barcode,
                    o => o.MapFrom(s => s.Copy.Barcode));
        }
    }
}
