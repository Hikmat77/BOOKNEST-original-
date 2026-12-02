using Application.DTOs;
using Application.Responses;
using Domain.Filters;

namespace Application.Interfaces;

public interface IBookService
{
    Task<ApiResponse<bool>> AddBookAsync(CreateBookDto dto);
    Task<ApiResponse<bool>> UpdateBookAsync(int id, UpdateBookDto dto);
    Task<ApiResponse<bool>> DeleteBookAsync(int id);
    Task<ApiResponse<bool>> DeactivateBookAsync(int id);
    Task<ApiResponse<BookDto>> GetBookAsync(int id);
    Task<PagedResponse<BookDto>> GetBooksAsync(BookFilter filter);
    Task<PagedResponse<BookDto>> GetBooksByAuthorIdAsync(int authorId, BookFilter filter);
}
