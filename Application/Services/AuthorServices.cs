using System.Net;
using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;

namespace Application.Services;

public class AuthorServices(
    IAuthorReporisotories authorReporisotories
    ) : IAuthorService
{
    private IAuthorReporisotories repository = authorReporisotories;

    public async Task<ApiResponse<bool>> AddAuthorAsync(CreateAuthorDto dto)
    {
        var author = new Author()
        {
            Fullname = dto.Fullname,
            Country = dto.Country,
            BirthYear = dto.BirthYear
        };
        var res = await repository.AddAuthorAsync(author);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Added!", res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Not added.", res);
    }

    public async Task<ApiResponse<bool>> DeleteAuthorAsync(int id)
    {
        var res = await repository.DeleteAuthorAsync(id);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Deleted!", res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Not deleted.", res);
    }

    public async Task<ApiResponse<bool>> DeactivateAuthorAsync(int id)
    {
        var res = await repository.DeactivateAuthorAsync(id);
        return res
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Deactivated!", res)
        : new ApiResponse<bool>(HttpStatusCode.NotFound, "No author with given id.", res);
    }

    public async Task<ApiResponse<AuthorDto>> GetAuthorAsync(int id)
    {
        var author = await repository.GetAuthorAsync(id);
        if (author is null)
        {
            return ApiResponse<AuthorDto>.FailureResponse(
                HttpStatusCode.NotFound,
                "No author with given id.");
        }

        var res = new AuthorDto()
        {
            Id = author.Id,
            Fullname = author.Fullname,
            Country = author.Country,
            BirthYear = author.BirthYear,
            IsActive = author.IsActive
        };
        return new ApiResponse<AuthorDto>(HttpStatusCode.OK, "Author with given id.", res);
    }

    public async Task<PagedResponse<AuthorDto>> GetAuthorsAsync(AuthorFilter filter)
    {
        var authors = await repository.GetAuthorsAsync(filter);
        var items = authors.Items.Select(x=>new AuthorDto()
        {
            Id = x.Id,
            Fullname = x.Fullname,
            Country = x.Country,
            BirthYear = x.BirthYear,
            IsActive = x.IsActive
        }).ToList();
        return new PagedResponse<AuthorDto>(
            items,
            authors.TotalCount,
            authors.PageNumber,
            authors.PageSize,
            "List of authors.");
    }

    public async Task<PagedResponse<AuthorWithBooks>> GetAuthorsWithBooksAsync(AuthorFilter filter)
    {
        var authors = await repository.GetAuthorsAsync(filter);
        var items = new List<AuthorWithBooks>();
        foreach (var x in authors.Items)
        {
            items.Add(new AuthorWithBooks()
            {
                Id = x.Id,
                Fullname = x.Fullname,
                Country = x.Country,
                BirthYear = x.BirthYear,
                IsActive = x.IsActive,
                Books = x.Books.Select(b=>new BookDto()
                {
                    Id = b.Id,
                    Title = b.Title,
                    PublishedYear = b.PublishedYear,
                    TotalCopies = b.TotalCopies,
                    AuthorId = b.AuthorId,
                    IsActive = b.IsActive,
                    Genres = b.Genres.Select(g => new GenreDto()
                    {
                        Id = g.Id,
                        Name = g.Name
                    }).ToList()
                }).ToList()
            });
        }
        return new PagedResponse<AuthorWithBooks>(
            items,
            authors.TotalCount,
            authors.PageNumber,
            authors.PageSize,
            "List of authors with books.");
    }

    public async Task<ApiResponse<bool>> UpdateAuthorAsync(int id, UpdateAuthorDto dto)
    {
        var author = new Author()
        {
            Id = id,
            Fullname = dto.Fullname,
            Country = dto.Country,
            BirthYear = dto.BirthYear,
            IsActive = dto.IsActive
        };
        var res = await repository.UpdateAuthorAsync(author);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Updated!", res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Not updated.", res);
    }
}
