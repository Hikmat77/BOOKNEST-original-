using Domain.Models;
using Domain.Filters;
namespace Domain.Interfaces;

public interface IBookRepositories
{
    Task<bool> AddBookAsync(Book book, List<int> genreIds);
    Task<bool> UpdateBookAsync(Book book, List<int> genreIds);
    Task<bool> DeleteBookAsync(int id);
    Task<bool> DeactivateBookAsync(int id);
    Task<Book?> GetBookAsync(int id);
    Task<PagedResult<Book>> GetBooksAsync(BookFilter filter);
    Task<PagedResult<Book>> GetBooksByAuthorIdAsync(int authorid, BookFilter filter);
}