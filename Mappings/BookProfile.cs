using AutoMapper;
using Library_Management_System.DTOs.Book;
using Library_Management_System.Models;

namespace Library_Management_System.Mappings
{
    public class BookProfile : Profile
    {
        public BookProfile()
        {
            CreateMap<BookCreateDto, Book>();

            CreateMap<BookUpdateDto, Book>();

            CreateMap<Book, BookReadDto>();
        }
    }
}
