using AutoMapper;
using Library_Management_System.DTOs.Book;
using Library_Management_System.DTOs.Common;
using Library_Management_System.Models;
using Library_Management_System.Services.Interfaces;
using Library_Management_System.UOW.Interaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace Library_Management_System.Services.Implementations
{
    public class BookService : IBookService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        private readonly ILogger<BookService> _logger;
        private readonly IMemoryCache _cache;
        private readonly IDistributedCache _distributedCache;
        public BookService(IUnitOfWork uow, IMapper mapper, ILogger<BookService> logger, IMemoryCache cache, IDistributedCache distributedCache)
        {
            _uow = uow;
            _mapper = mapper;
            _logger = logger;
            _cache = cache;
            _distributedCache = distributedCache;
        }
        public async Task<BookReadDto> CreateAsync(BookCreateDto dto)
        {
            var book = _mapper.Map<Book>(dto);
            await _uow.Books.AddAsync(book);
            await _uow.SaveChangesAsync();
            return _mapper.Map<BookReadDto>(book);
        }

        public async Task DeleteAsync(int id)
        {
            var book = await _uow.Books.GetByIdAsync(id) ?? throw new Exception("Book not found");
            _uow.Books.Delete(book);
            await _uow.SaveChangesAsync();
        }

        public async Task<List<BookReadDto>> GetAllAsync()
        {

            //In-Memory Caching
            const string cacheKey = "books_all";

            if(_cache.TryGetValue(cacheKey, out List<BookReadDto> cachedBooks))
            {
                return cachedBooks;
            }
            var books = await _uow.Books.GetAllAsync();
            _logger.LogInformation("Books fetched successfully. Count: {Count}", books.Count());
            var result = _mapper.Map<List<BookReadDto>>(books);
            //Absolute Expiration
            //_cache.Set(cacheKey, result, TimeSpan.FromMinutes(2));

            //Sliding Expiration
            _cache.Set(cacheKey, result, new MemoryCacheEntryOptions
            {
                SlidingExpiration = TimeSpan.FromMinutes(2)
            });

            return result;
        }
        public async Task<List<BookReadDto>> GetAllAsyncRedis()
        {
            //Redis Cache
            const string BooksCacheKey = "books_all";
            var cachedData = await _distributedCache.GetStringAsync(BooksCacheKey);

            if (cachedData != null)
            {
                return JsonSerializer.Deserialize<List<BookReadDto>>(cachedData)!;
            }

            var books = await _uow.Books.GetAllAsync();
            var result = _mapper.Map<List<BookReadDto>>(books);

            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(2)
            };

            await _distributedCache.SetStringAsync(
                BooksCacheKey,
                JsonSerializer.Serialize(result),
                options);

            return result;

        }

        public async Task<BookReadDto> GetByIdAsync(int id)
        {
            var book = await _uow.Books.GetByIdAsync(id) ?? throw new Exception("Book not found");
            return _mapper.Map<BookReadDto>(book);

        }

        public async Task<PagedResult<BookReadDto>> GetPagedAsync(PaginationParams paginationParams, BookFilterParams filters, 
            SortParams sort, SearchParams search)
        {
        // Build query (NO DB call yet)
            var query = _uow.Books.Query();

        //Apply Searching
            if(!string.IsNullOrWhiteSpace(search.SearchTerm))
            {
                var term = search.SearchTerm.ToLower();
                query = query.Where(b =>
                       b.Title.ToLower().Contains(term) ||
                       b.Author.ToLower().Contains(term) ||
                       b.Category.ToLower().Contains(term)
                );
            }

        //Apply Filtering

            //Title filter
            if(!string.IsNullOrWhiteSpace(filters.Title))
            {
                query = query.Where(b => b.Title.Contains(filters.Title));
            }

            //Author filter
            if(!string.IsNullOrWhiteSpace(filters.Author))
            {
                query = query.Where(b => b.Author.Contains(filters.Author));
            }
            //Category filter
            if(!string.IsNullOrWhiteSpace(filters.Category))
            {
                query = query.Where(b => b.Category == filters.Category);
            }
            //Published Date Range filter
            if(filters.PublishedFrom.HasValue)
            {
                query = query.Where(b => b.PublishedDate >= filters.PublishedFrom);
            }
            if (filters.PublishedTo.HasValue)
            {
                query = query.Where(b => b.PublishedDate <= filters.PublishedTo);
            }
        //Apply Sorting
            if (!string.IsNullOrWhiteSpace(sort.SortBy))
            {
                query = sort.SortBy.ToLower() switch
                {
                    "title" => sort.SortDirection == "desc"
                        ? query.OrderByDescending(b => b.Title)
                        : query.OrderBy(b => b.Title),

                    "author" => sort.SortDirection == "desc"
                        ? query.OrderByDescending(b => b.Author)
                        : query.OrderBy(b => b.Author),

                    "publisheddate" => sort.SortDirection == "desc"
                        ? query.OrderByDescending(b => b.PublishedDate)
                        : query.OrderBy(b => b.PublishedDate),

                    "category" => sort.SortDirection == "desc"
                        ? query.OrderByDescending(b => b.Category)
                        : query.OrderBy(b => b.Category),

                    _ => query.OrderBy(b => b.Id) // default sort
                };
            }
            else
            {
                query = query.OrderBy(b => b.Id); // default sort
            }
        // Get total count first
            var totalCount = await query.CountAsync();

        // Apply pagination
            var books = await query
                .Skip((paginationParams.PageNumber - 1) * paginationParams.PageSize)
                .Take(paginationParams.PageSize)
                .ToListAsync();

            _logger.LogInformation(
               "Fetched books page {PageNumber} with page size {PageSize}",
               paginationParams.PageNumber,
               paginationParams.PageSize
           );

        // Map to DTO
            var items = _mapper.Map<List<BookReadDto>>(books);

        // Return paged result
            return new PagedResult<BookReadDto>
            {
                PageNumber = paginationParams.PageNumber,
                PageSize = paginationParams.PageSize,
                TotalCount = totalCount,
                Items = items
            };
        }

        public async Task UpdateAsync(int id, BookUpdateDto dto)
        {
            var book = await _uow.Books.GetByIdAsync(id) ?? throw new Exception("Book not found");
            _mapper.Map(dto, book);
            _uow.Books.Update(book);
            await _uow.SaveChangesAsync();
        }
    }
}
