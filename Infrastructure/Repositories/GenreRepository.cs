using Domain.Interfaces;
using Domain.Models;
using Domain.Filters;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class GenreRepository(AppDbContext appDbContext) : IGenreRepositories
{
    private readonly AppDbContext _context = appDbContext;

    public async Task<bool> AddGenreAsync(Genre genre)
    {
        _context.Genres.Add(genre);
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<bool> DeleteGenreAsync(int id)
    {
        var genre = await _context.Genres.FirstOrDefaultAsync(x => x.Id == id);
        if (genre != null)
        {
            _context.Genres.Remove(genre);
        }
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<bool> DeactivateGenreAsync(int id)
    {
        var genre = await _context.Genres.FirstOrDefaultAsync(x => x.Id == id);
        if (genre is null)
        {
            return false;
        }

        if (!genre.IsActive)
        {
            return true;
        }

        genre.IsActive = false;
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<Genre?> GetGenreAsync(int id)
    {
        return await _context.Genres
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<PagedResult<Genre>> GetGenresAsync(GenreFilter filter)
    {
        var query = _context.Genres.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Name))
        {
            var name = filter.Name.Trim();
            query = query.Where(x => x.Name.Contains(name));
        }

        if (filter.IsActive.HasValue)
        {
            query = query.Where(x => x.IsActive == filter.IsActive.Value);
        }

        var totalCount = await query.CountAsync();
        var skip = (int)Math.Min((long)(filter.PageNumber - 1) * filter.PageSize, int.MaxValue);
        var items = await query
            .OrderBy(x => x.Id)
            .Skip(skip)
            .Take(filter.PageSize)
            .ToListAsync();

        return new PagedResult<Genre>(items, totalCount, filter.PageNumber, filter.PageSize);
    }

    public async Task<bool> UpdateGenreAsync(Genre genre)
    {
        var existingGenre = await _context.Genres.FirstOrDefaultAsync(x => x.Id == genre.Id);
        if (existingGenre != null)
        {
            existingGenre.Name = genre.Name;
            existingGenre.IsActive = genre.IsActive;
        }
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<int> GetGenresAmountAsync()
    {
        return await _context.Genres.CountAsync();
    }
}