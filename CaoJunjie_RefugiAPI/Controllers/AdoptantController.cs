using CaoJunjie_API.Services;
using Microsoft.AspNetCore.Mvc;

namespace CaoJunjie_API.Controllers;

[ApiController]
[Route("api/adoptants")]
public class AdoptantController
{
    private readonly AdoptantService _adoptantService;
    public AdoptantController(AdoptantService adoptantService)
    {
        _adoptantService = adoptantService;
    }

    [HttpGet("{dni}/animals")]
    public async Task<IActionResult> GetAnimalsPerDNI(string dni)
    {
        return await _adoptantService.GetAnimalsPerDNI(dni);
    }

    [HttpPut("{dni}/adopta/{codiXip}")]
    public async Task<IActionResult> Adoptar(string dni, string codiXip)
    {
        return await _adoptantService.Adoptar(dni, codiXip);
    }
}