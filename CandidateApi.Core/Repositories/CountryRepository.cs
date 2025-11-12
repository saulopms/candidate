using CandidateApi.Core.Data;
using CandidateApi.Core.Domain;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CandidateApi.Core.Repositories;

public class CountryRepository : ICountryRepository
{
    private readonly AppDbContext _db;
    public CountryRepository(AppDbContext db) => _db = db;

    public async Task<IEnumerable<Country>> GetAllAsync()
    {
        return await _db.Countries.AsNoTracking().ToListAsync();
    }

    public async Task<Country?> GetByIdAsync(int id)
    {
        return await _db.Countries.FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Country> AddAsync(Country country)
    {
        _db.Countries.Add(country);
        await _db.SaveChangesAsync();
        return country;
    }

    public async Task<Country?> UpdateAsync(Country country)
    {
        var existing = await _db.Countries.FirstOrDefaultAsync(c => c.Id == country.Id);
        if (existing == null) return null;

        existing.Name = country.Name;
        existing.IsoCode = country.IsoCode;

        await _db.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _db.Countries.FindAsync(id);
        if (existing == null) return false;
        _db.Countries.Remove(existing);
        await _db.SaveChangesAsync();
        return true;
    }
}