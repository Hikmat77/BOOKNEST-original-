using Domain.Interfaces;
using Domain.Models;
using Domain.Filters;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class BookRepository(AppDbContext appDbContext) : IBookRepositories
{
    private readonly AppDbContext _context = appDbContext;

    public async Task<bool> AddBookAsync(Book book, List<int> genreIds)
    {
        var genres = await GetGenresAsync(genreIds);
        if (genres == null)
        {
            return false;
        }
        book.Genres = genres;
        _context.Books.Add(book);
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<bool> DeleteBookAsync(int id)
    {
        var book = await _context.Books.FirstOrDefaultAsync(x => x.Id == id);
        if (book != null)
        {
            _context.Books.Remove(book);
        }
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<bool> DeactivateBookAsync(int id)
    {
        var book = await _context.Books.FirstOrDefaultAsync(x => x.Id == id);
        if (book is null)
        {
            return false;
        }

        if (!book.IsActive)
        {
            return true;
        }

        book.IsActive = false;
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<Book?> GetBookAsync(int id)
    {
        return await _context.Books
            .Include(x => x.Genres)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<PagedResult<Book>> GetBooksAsync(BookFilter filter)
    {
        var query = _context.Books
            .AsNoTracking()
            .Include(x => x.Genres)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Title))
        {
            var title = filter.Title.Trim();
            query = query.Where(x => x.Title.Contains(title));
        }

        if (filter.AuthorId.HasValue)
        {
            query = query.Where(x => x.AuthorId == filter.AuthorId.Value);
        }

        if (filter.GenreId.HasValue)
        {
            query = query.Where(x => x.Genres.Any(g => g.Id == filter.GenreId.Value));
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

        return new PagedResult<Book>(items, totalCount, filter.PageNumber, filter.PageSize);
    }

    public async Task<PagedResult<Book>> GetBooksByAuthorIdAsync(int authorid, BookFilter filter)
    {
        filter.AuthorId = authorid;
        return await GetBooksAsync(filter);
    }

    public async Task<bool> UpdateBookAsync(Book book, List<int> genreIds)
    {
        var existingBook = await _context.Books
            .Include(x => x.Genres)
            .FirstOrDefaultAsync(x => x.Id == book.Id);
        if (existingBook != null)
        {
            var genres = await GetGenresAsync(genreIds);
            if (genres == null)
            {
                return false;
            }
            existingBook.Title = book.Title;
            existingBook.PublishedYear = book.PublishedYear;
            existingBook.TotalCopies = book.TotalCopies;
            existingBook.IsActive = book.IsActive;
            existingBook.Genres = genres;
        }
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    private async Task<List<Genre>?> GetGenresAsync(List<int> genreIds)
    {
        var uniqueGenreIds = genreIds.Distinct().ToList();
        var genres = await _context.Genres
            .Where(x => uniqueGenreIds.Contains(x.Id))
            .ToListAsync();
        return genres.Count == uniqueGenreIds.Count ? genres : null;
    }
}