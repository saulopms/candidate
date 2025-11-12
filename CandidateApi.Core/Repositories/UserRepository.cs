using CandidateApi.Core.Data;
using CandidateApi.Core.Domain;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace CandidateApi.Core.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _db;
    public UserRepository(AppDbContext db) => _db = db;

    public async Task<User?> GetByUsernameAsync(string username)
    {
        return await _db.Users.FirstOrDefaultAsync(u => u.Username == username);
    }
}