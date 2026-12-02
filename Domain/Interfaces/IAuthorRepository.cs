using Domain.Models;
using Domain.Filters;

namespace Domain.Interfaces;

public interface IAuthorReporisotories
{
    Task<bool> AddAuthorAsync(Author author);
    Task<bool> UpdateAuthorAsync(Author author);
    Task<bool> DeleteAuthorAsync(int id);
    Task<bool> DeactivateAuthorAsync(int id);
    Task<Author?> GetAuthorAsync(int id);
    Task<PagedResult<Author>> GetAuthorsAsync(AuthorFilter filter);
}