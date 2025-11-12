using CandidateApi.Core.Data;
using CandidateApi.Core.Domain;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CandidateApi.Core.Repositories;

public class LogRepository : ILogRepository
{
    private readonly AppDbContext _db;
    public LogRepository(AppDbContext db) => _db = db;

    public async Task AddAsync(LogEntry entry)
    {
        _db.Logs.Add(entry);
        await _db.SaveChangesAsync();
    }

    public async Task<IEnumerable<LogEntry>> GetAllAsync()
    {
        return await _db.Logs.AsNoTracking().OrderByDescending(l => l.Timestamp).ToListAsync();
    }
}