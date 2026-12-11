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
[Route("api/v{version:apiVersion}/authors")]
public class AuthorsController(
    IAuthorService authorService,
    ILogger<AuthorsController> logger) : ControllerBase
{
    private IAuthorService service = authorService;
    private ILogger<AuthorsController> _logger = logger;

    [HttpPost]
    public async Task<ApiResponse<bool>> AddAuthor(CreateAuthorDto dto)
    {
        _logger.LogInformation("POST api/authors {date}", DateTime.Now);
        return await service.AddAuthorAsync(dto);
    }

    [HttpPut("{id:int}")]
    public async Task<ApiResponse<bool>> UpdateAuthor(int id, UpdateAuthorDto dto)
    {
        _logger.LogInformation("PUT api/authors/{id} {date}", id, DateTime.Now);
        return await service.UpdateAuthorAsync(id, dto);
    }

    [HttpDelete]
    [Authorize(Roles = "Admin")]
    public async Task<ApiResponse<bool>> DeleteAuthor(int id)
    {
        _logger.LogInformation("DELETE api/authors?id={id} {date}", id, DateTime.Now);
        return await service.DeleteAuthorAsync(id);
    }

    [HttpPatch("{id:int}/deactivate")]
    [Authorize(Roles = "Admin")]
    public async Task<ApiResponse<bool>> DeactivateAuthor(int id)
    {
        _logger.LogInformation("PATCH api/authors/{id}/deactivate {date}", id, DateTime.Now);
        return await service.DeactivateAuthorAsync(id);
    }

    [HttpGet("{id:int}")]
    public async Task<ApiResponse<AuthorDto>> GetAuthor(int id)
    {
        _logger.LogInformation("GET api/authors/{id} {date}", id, DateTime.Now);
        return await service.GetAuthorAsync(id);
    }

    [HttpGet]
    public async Task<PagedResponse<AuthorDto>> GetAuthors([FromQuery] AuthorFilter filter)
    {
        _logger.LogInformation("GET api/authors {date}", DateTime.Now);
        return await service.GetAuthorsAsync(filter);
    }

    [HttpGet("authors-with-books")]
    public async Task<PagedResponse<AuthorWithBooks>> GetAuthorsWithBooks([FromQuery] AuthorFilter filter)
    {
        _logger.LogInformation("GET api/authors/authors-with-books {date}", DateTime.Now);
        return await service.GetAuthorsWithBooksAsync(filter);
    }
}