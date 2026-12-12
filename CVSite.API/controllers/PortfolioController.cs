using CVSite.Service;
using Microsoft.AspNetCore.Mvc;

namespace CVSite.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PortfolioController : ControllerBase
{
    private readonly IGitHubService _gitHubService;
    public PortfolioController(IGitHubService gitHubService)
    {
        _gitHubService = gitHubService;
    }

    [HttpGet]
    public async Task<IActionResult> GetPortfolio()
    {
        return Ok(await _gitHubService.GetPortfolio());
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search(string? name, string? language, string? user)
    {
        return Ok(await _gitHubService.SearchRepositories(name, language, user));
    }
}