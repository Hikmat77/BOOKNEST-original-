using Domain.Models;
using Domain.Filters;

namespace Domain.Interfaces;

public interface IGenreRepositories
{
    Task<bool> AddGenreAsync(Genre genre);
    Task<bool> UpdateGenreAsync(Genre genre);
    Task<bool> DeleteGenreAsync(int id);
    Task<bool> DeactivateGenreAsync(int id);
    Task<Genre?> GetGenreAsync(int id);
    Task<PagedResult<Genre>> GetGenresAsync(GenreFilter filter);
}