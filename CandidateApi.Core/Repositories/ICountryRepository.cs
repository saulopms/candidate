using CandidateApi.Core.Domain;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CandidateApi.Core.Repositories;

public interface ICountryRepository
{
    Task<IEnumerable<Country>> GetAllAsync();
    Task<Country?> GetByIdAsync(int id);
    Task<Country> AddAsync(Country country);
    Task<Country?> UpdateAsync(Country country);
    Task<bool> DeleteAsync(int id);
}