using Application.DTOs;
using Application.Responses;
using Domain.Filters;

namespace Application.Interfaces;

public interface IGenreService
{
    Task<ApiResponse<bool>> AddGenreAsync(CreateGenreDto dto);
    Task<ApiResponse<bool>> UpdateGenreAsync(int id, UpdateGenreDto dto);
    Task<ApiResponse<bool>> DeleteGenreAsync(int id);
    Task<ApiResponse<bool>> DeactivateGenreAsync(int id);
    Task<ApiResponse<GenreDto>> GetGenreAsync(int id);
    Task<PagedResponse<GenreDto>> GetGenresAsync(GenreFilter filter);
}
