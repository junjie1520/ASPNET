using CaoJunjie_API.Services;
using Microsoft.AspNetCore.Mvc;

namespace CaoJunjie_API.Controllers;

[ApiController]
[Route("api/adoptant")]
public class AdoptantController
{
    private readonly AdoptantService _adoptantService;
    public AdoptantController(AdoptantService adoptantService)
    {
        _adoptantService = adoptantService;
    }

    [HttpGet("{dni}/animals")]
    public async Task<IActionResult> GetAnimalsPerDNI(String dni)
    {
        return await _adoptantService.GetAnimalsPerDNI(dni);
    }
}