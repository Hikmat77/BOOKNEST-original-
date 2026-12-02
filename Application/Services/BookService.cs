using System.Net;
using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;

namespace Application.Services;

public class BookService(IBookRepositories bookRepositories) : IBookService
{
    private IBookRepositories repository = bookRepositories;
    public async Task<ApiResponse<bool>> AddBookAsync(CreateBookDto dto)
    {
        var book = new Book()
        {
            Title = dto.Title,
            PublishedYear = dto.PublishedYear,
            TotalCopies = dto.TotalCopies,
            AuthorId = dto.AuthorId
        };
        var res = await repository.AddBookAsync(book, dto.GenreIds);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Added!", res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Not added.", res);
    }

    public async Task<ApiResponse<bool>> DeleteBookAsync(int id)
    {
        var res = await repository.DeleteBookAsync(id);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Deleted!", res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Not deleted.", res);
    }

    public async Task<ApiResponse<bool>> DeactivateBookAsync(int id)
    {
        var res = await repository.DeactivateBookAsync(id);
        return res
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Deactivated!", res)
        : new ApiResponse<bool>(HttpStatusCode.NotFound, "No book with given id.", res);
    }

    public async Task<ApiResponse<BookDto>> GetBookAsync(int id)
    {
        var book = await repository.GetBookAsync(id);
        if (book is null)
        {
            return ApiResponse<BookDto>.FailureResponse(
                HttpStatusCode.NotFound,
                "No book with given id.");
        }

        var res = new BookDto()
        {
            Id = book.Id,
            Title = book.Title,
            PublishedYear = book.PublishedYear,
            TotalCopies = book.TotalCopies,
            AuthorId = book.AuthorId,
            IsActive = book.IsActive,
            Genres = book.Genres.Select(x => new GenreDto()
            {
                Id = x.Id,
                Name = x.Name
            }).ToList()
        };
        return new ApiResponse<BookDto>(HttpStatusCode.OK, "Book with given id.", res);
    }

    public async Task<PagedResponse<BookDto>> GetBooksAsync(BookFilter filter)
    {
        var books = await repository.GetBooksAsync(filter);
        var items = books.Items.Select(x=>new BookDto()
        {
            Id = x.Id,
            Title = x.Title,
            PublishedYear = x.PublishedYear,
            TotalCopies = x.TotalCopies,
            AuthorId = x.AuthorId,
            IsActive = x.IsActive,
            Genres = x.Genres.Select(g => new GenreDto()
            {
                Id = g.Id,
                Name = g.Name
            }).ToList()
        }).ToList();
        return new PagedResponse<BookDto>(
            items,
            books.TotalCount,
            books.PageNumber,
            books.PageSize,
            "List of books.");
    }

    public async Task<PagedResponse<BookDto>> GetBooksByAuthorIdAsync(int authorId, BookFilter filter)
    {
        var books = await repository.GetBooksByAuthorIdAsync(authorId, filter);
        var items = books.Items.Select(x=>new BookDto()
        {
            Id = x.Id,
            Title = x.Title,
            PublishedYear = x.PublishedYear,
            TotalCopies = x.TotalCopies,
            AuthorId = x.AuthorId,
            IsActive = x.IsActive,
            Genres = x.Genres.Select(g => new GenreDto()
            {
                Id = g.Id,
                Name = g.Name
            }).ToList()
        }).ToList();
        return new PagedResponse<BookDto>(
            items,
            books.TotalCount,
            books.PageNumber,
            books.PageSize,
            "List of books by author.");
    }

    public async Task<ApiResponse<bool>> UpdateBookAsync(int id, UpdateBookDto dto)
    {
        var book = new Book()
        {
            Id = id,
            Title = dto.Title,
            PublishedYear = dto.PublishedYear,
            TotalCopies = dto.TotalCopies,
            IsActive = dto.IsActive
        };
        var res = await repository.UpdateBookAsync(book, dto.GenreIds);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Updated!", res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Not updated.", res);
    }
}
