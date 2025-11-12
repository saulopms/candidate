using CandidateApi.Core.Auth;
using CandidateApi.Core.Models;
using CandidateApi.Core.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace CandidateApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUserRepository _users;
    private readonly ITokenService _tokenService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IUserRepository users, ITokenService tokenService, ILogger<AuthController> logger)
    {
        _users = users;
        _tokenService = tokenService;
        _logger = logger;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest req)
    {
        var user = await _users.GetByUsernameAsync(req.Username);
        if (user == null || user.Password != req.Password)
        {
            throw new UnauthorizedAccessException($"Login failed for user: {req.Username}");
        }
        var token = _tokenService.GenerateToken(user);
        return Ok(new { token });
    }    
}