using Asp.Versioning;
using FluentValidation;
using Library_Management_System.DTOs.Book;
using Library_Management_System.DTOs.Common;
using Library_Management_System.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.AspNetCore.RateLimiting;

namespace Library_Management_System.Controllers
{
    [ApiController]
    [ApiVersion("2.0")]
    [ApiExplorerSettings(GroupName = "v2")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _service;
        public BooksController(IBookService service)
        {
            _service = service;
        }

        [Authorize(Policy = "CanReadBooks")]
        [EnableRateLimiting("books-read")]
        [HttpGet]
        //[ResponseCache(Duration = 60)] -- Response Caching
        [OutputCache(Duration = 60)] // -- Output Caching
        public async Task<IActionResult> GetAll()
            => Ok(await _service.GetAllAsync());


        [EnableRateLimiting("throttle")]
        [HttpPost("process")]
        public async Task<IActionResult> Process()
        {
            //await Task.Delay(2000); // simulate work
            return Ok("Processed");
        }


        [HttpGet("Redis")]
        public async Task<IActionResult> GetAllRedis()
            => Ok(await _service.GetAllAsyncRedis());

        [EnableRateLimiting("fixed")]
        [HttpGet("RateLimiting")]
        public IActionResult GetAllRateLimiting()
        {
            return Ok("Rate limited endpoint");
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
            => Ok(await _service.GetByIdAsync(id));

        [HttpPost] //Fluent Validation
        public async Task<IActionResult> Create(BookCreateDto dto, IValidator<BookCreateDto> validator)
        {
            var validationResult = await validator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            var result = await _service.CreateAsync(dto);   
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, BookUpdateDto dto)
        {
            await _service.UpdateAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }

        [Authorize(Roles = "Admin,Member")]
        [HttpGet("search-filter-sort-paged")]
        public async Task<ActionResult<PagedResult<BookReadDto>>> GetBooks([FromQuery] PaginationParams paginationParams, 
                                                                           [FromQuery] BookFilterParams bookFilterParams,
                                                                           [FromQuery] SortParams sortParams,
                                                                           [FromQuery] SearchParams searchParams)
        {
            return await _service.GetPagedAsync(paginationParams, bookFilterParams, sortParams, searchParams);
        }

    }
}
