using Application.DTOs;
using Application.Responses;
using Domain.Filters;

namespace Application.Interfaces;

public interface IAuthorService
{
    Task<ApiResponse<bool>> AddAuthorAsync(CreateAuthorDto dto);
    Task<ApiResponse<bool>> UpdateAuthorAsync(int id, UpdateAuthorDto dto);
    Task<ApiResponse<bool>> DeleteAuthorAsync(int id);
    Task<ApiResponse<bool>> DeactivateAuthorAsync(int id);
    Task<ApiResponse<AuthorDto>> GetAuthorAsync(int id);
    Task<PagedResponse<AuthorDto>> GetAuthorsAsync(AuthorFilter filter);
    Task<PagedResponse<AuthorWithBooks>> GetAuthorsWithBooksAsync(AuthorFilter filter);
}
