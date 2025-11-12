using CandidateApi.Core.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CandidateApi.Services;

public interface ICountryService
{
    Task<IEnumerable<CountryDto>> GetAllAsync();
    Task<CountryDto?> GetByIdAsync(int id);
    Task<CountryDto> CreateAsync(CreateCountryDto dto);
    Task<CountryDto?> UpdateAsync(int id, UpdateCountryDto dto);
    Task<bool> DeleteAsync(int id);
}