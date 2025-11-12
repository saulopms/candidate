using CandidateApi.Core.Domain;

namespace CandidateApi.Core.Auth;

public interface ITokenService
{
    string GenerateToken(User user);
}