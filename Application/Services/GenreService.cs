using System.Net;
using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;

namespace Application.Services;

public class GenreService(IGenreRepositories genreRepository) : IGenreService
{
    private IGenreRepositories repository = genreRepository;
    public async Task<ApiResponse<bool>> AddGenreAsync(CreateGenreDto dto)
    {
        var genre = new Genre()
        {
            Name = dto.Name
        };
        var res = await repository.AddGenreAsync(genre);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Added!", res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Not added.", res);
    }

    public async Task<ApiResponse<bool>> DeleteGenreAsync(int id)
    {
        var res = await repository.DeleteGenreAsync(id);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Deleted!", res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Not deleted.", res);
    }

    public async Task<ApiResponse<bool>> DeactivateGenreAsync(int id)
    {
        var res = await repository.DeactivateGenreAsync(id);
        return res
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Deactivated!", res)
        : new ApiResponse<bool>(HttpStatusCode.NotFound, "No genre with given id.", res);
    }

    public async Task<ApiResponse<GenreDto>> GetGenreAsync(int id)
    {
        var genre = await repository.GetGenreAsync(id);
        if (genre is null)
        {
            return ApiResponse<GenreDto>.FailureResponse(
                HttpStatusCode.NotFound,
                "No genre with given id.");
        }

        var res = new GenreDto()
        {
            Id = genre.Id,
            Name = genre.Name,
            IsActive = genre.IsActive
        };
        return new ApiResponse<GenreDto>(HttpStatusCode.OK, "Genre with given id.", res);
    }

    public async Task<PagedResponse<GenreDto>> GetGenresAsync(GenreFilter filter)
    {
        var genres = await repository.GetGenresAsync(filter);
        var items = genres.Items.Select(x=>new GenreDto()
        {
            Id = x.Id,
            Name = x.Name,
            IsActive = x.IsActive
        }).ToList();
        return new PagedResponse<GenreDto>(
            items,
            genres.TotalCount,
            genres.PageNumber,
            genres.PageSize,
            "List of genres.");
    }

    public async Task<ApiResponse<bool>> UpdateGenreAsync(int id, UpdateGenreDto dto)
    {
        var genre = new Genre()
        {
            Id = id,
            Name = dto.Name,
            IsActive = dto.IsActive
        };
        var res = await repository.UpdateGenreAsync(genre);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Updated!", res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Not updated.", res);
    }
}
