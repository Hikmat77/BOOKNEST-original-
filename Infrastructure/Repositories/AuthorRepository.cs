using Domain.Interfaces;
using Domain.Models;
using Domain.Filters;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class AuthorRepository(AppDbContext appDbContext) : IAuthorReporisotories
{
    private readonly AppDbContext _context = appDbContext;

    public async Task<bool> AddAuthorAsync(Author author)
    {
        _context.Authors.Add(author);
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<bool> DeleteAuthorAsync(int id)
    {
        var author = await _context.Authors.FirstOrDefaultAsync(x => x.Id == id);
        if (author != null)
        {
            _context.Authors.Remove(author);
        }
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<bool> DeactivateAuthorAsync(int id)
    {
        var author = await _context.Authors.FirstOrDefaultAsync(x => x.Id == id);
        if (author is null)
        {
            return false;
        }

        if (!author.IsActive)
        {
            return true;
        }

        author.IsActive = false;
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<Author?> GetAuthorAsync(int id)
    {
        return await _context.Authors
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<PagedResult<Author>> GetAuthorsAsync(AuthorFilter filter)
    {
        var query = _context.Authors
            .AsNoTracking()
            .Include(x => x.Books)
            .ThenInclude(x => x.Genres)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Fullname))
        {
            var fullname = filter.Fullname.Trim();
            query = query.Where(x => x.Fullname.Contains(fullname));
        }

        if (!string.IsNullOrWhiteSpace(filter.Country))
        {
            var country = filter.Country.Trim();
            query = query.Where(x => x.Country.Contains(country));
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

        return new PagedResult<Author>(items, totalCount, filter.PageNumber, filter.PageSize);
    }

    public async Task<bool> UpdateAuthorAsync(Author author)
    {
        var existingAuthor = await _context.Authors.FirstOrDefaultAsync(x => x.Id == author.Id);
        if (existingAuthor != null)
        {
            existingAuthor.Fullname = author.Fullname;
            existingAuthor.Country = author.Country;
            existingAuthor.BirthYear = author.BirthYear;
            existingAuthor.IsActive = author.IsActive;
        }
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<int> GetAuthorsAmountAsync()
    {
        return await _context.Authors.CountAsync();
    }
}