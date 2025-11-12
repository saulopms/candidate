using CandidateApi.Core.DTOs;
using CandidateApi.Core.Domain;
using CandidateApi.Core.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Reflection.Metadata.Ecma335;

namespace CandidateApi.Services;

public class CountryService : ICountryService
{
    private readonly ICountryRepository _repo;
    public CountryService(ICountryRepository repo) => _repo = repo;

    public async Task<IEnumerable<CountryDto>> GetAllAsync()
    {
        var items = await _repo.GetAllAsync();
        return items.Select(MapToDto);
    }

    public async Task<CountryDto?> GetByIdAsync(int id)
    {
        var item = await _repo.GetByIdAsync(id);
        return item == null ? null : MapToDto(item);
    }

    public async Task<CountryDto> CreateAsync(CreateCountryDto dto)
    {
        var country = new Country
        {
            Name = dto.Name,
            IsoCode = dto.IsoCode
        };
        var created = await _repo.AddAsync(country);
        return MapToDto(created);
    }

    public async Task<CountryDto?> UpdateAsync(int id, UpdateCountryDto dto)
    {
        var existing = await _repo.GetByIdAsync(id);

        if (existing == null)
        {
            return null;
        }

        existing.Name = dto.Name ?? existing.Name;
        existing.IsoCode = dto.IsoCode ?? existing.IsoCode;       

        var updated = await _repo.UpdateAsync(existing);
        return updated == null ? null : MapToDto(updated);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _repo.DeleteAsync(id);
    }

    private static CountryDto MapToDto(Country c)
    {
        return new CountryDto
        {
            Id = c.Id,
            Name = c.Name,
            IsoCode = c.IsoCode
        };
    }
}