using CandidateApi.Core.Domain;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CandidateApi.Core.Repositories;

public interface ILogRepository
{
    Task AddAsync(LogEntry entry);
    Task<IEnumerable<LogEntry>> GetAllAsync();
}