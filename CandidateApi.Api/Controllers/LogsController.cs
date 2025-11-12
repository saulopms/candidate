using CandidateApi.Core.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CandidateApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LogsController : ControllerBase
{
    private readonly ILogRepository _logs;
    public LogsController(ILogRepository logs) => _logs = logs;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _logs.GetAllAsync());
}