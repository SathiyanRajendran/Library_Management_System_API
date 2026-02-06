using Library_Management_System.DTOs.Book;
using Library_Management_System.DTOs.Common;

namespace Library_Management_System.Services.Interfaces
{
    public interface IBookService
    {
        Task<BookReadDto> CreateAsync(BookCreateDto dto);
        Task<List<BookReadDto>> GetAllAsync();
        Task<List<BookReadDto>> GetAllAsyncRedis();
        Task<BookReadDto> GetByIdAsync(int id);
        Task UpdateAsync(int id, BookUpdateDto dto);
        Task DeleteAsync (int id);

        Task<PagedResult<BookReadDto>> GetPagedAsync(PaginationParams paginationParams, BookFilterParams filters, SortParams sort, SearchParams searchParams);
    }
}
