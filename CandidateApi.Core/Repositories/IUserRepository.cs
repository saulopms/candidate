using CandidateApi.Core.Domain;
using System.Threading.Tasks;

namespace CandidateApi.Core.Repositories;

public interface IUserRepository
{
    Task<User?> GetByUsernameAsync(string username);
}