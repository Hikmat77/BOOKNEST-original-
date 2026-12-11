using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Asp.Versioning;
using Domain.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers.V1;

[ApiController]
[Authorize]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/book")]
public class BookController(
    IBookService bookService,
    ILogger<BookController> logger) : ControllerBase
{
    private IBookService service = bookService;
    private ILogger<BookController> _logger = logger;

    [HttpPost]
    public async Task<ApiResponse<bool>> AddBook(CreateBookDto dto)
    {
        _logger.LogInformation("POST api/book {date}", DateTime.Now);
        return await service.AddBookAsync(dto);
    }

    [HttpPut("{id:int}")]
    public async Task<ApiResponse<bool>> UpdateBook(int id, UpdateBookDto dto)
    {
        _logger.LogInformation("PUT api/book/{id} {date}", id, DateTime.Now);
        return await service.UpdateBookAsync(id, dto);
    }

    [HttpDelete]
    [Authorize(Roles = "Admin")]
    public async Task<ApiResponse<bool>> DeleteBook(int id)
    {
        _logger.LogInformation("DELETE api/book?id={id} {date}", id, DateTime.Now);
        return await service.DeleteBookAsync(id);
    }

    [HttpPatch("{id:int}/deactivate")]
    [Authorize(Roles = "Admin")]
    public async Task<ApiResponse<bool>> DeactivateBook(int id)
    {
        _logger.LogInformation("PATCH api/book/{id}/deactivate {date}", id, DateTime.Now);
        return await service.DeactivateBookAsync(id);
    }

    [HttpGet("{id:int}")]
    public async Task<ApiResponse<BookDto>> GetBook(int id)
    {
        _logger.LogInformation("GET api/book/{id} {date}", id, DateTime.Now);
        return await service.GetBookAsync(id);
    }

    [HttpGet]
    public async Task<PagedResponse<BookDto>> GetBooks([FromQuery] BookFilter filter)
    {
        _logger.LogInformation("GET api/book {date}", DateTime.Now);
        return await service.GetBooksAsync(filter);
    }

    [HttpGet("by-author/{authorId:int}")]
    public async Task<PagedResponse<BookDto>> GetBooksByAuthorId(
        int authorId,
        [FromQuery] BookFilter filter)
    {
        _logger.LogInformation("GET api/book/by-author/{authorId} {date}", authorId, DateTime.Now);
        return await service.GetBooksByAuthorIdAsync(authorId, filter);
    }
}