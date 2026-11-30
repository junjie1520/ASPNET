using CaoJunjie_API.Data;
using CaoJunjie_API.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CaoJunjie_API.Services;

public class AdoptantService
{
    private readonly RefugiContext db;

    public AdoptantService(RefugiContext db)
    {
        this.db = db;
    }
    // ================== Actividad 1 ====================
    
    // Nivel completa
    
    // e. GET /api/adoptants/{dni}/animals
    public async Task<IActionResult> GetAnimalsPerDNI(string dni)
    {
        Adoptant? adoptant = await db.Adoptant.FirstOrDefaultAsync(a => a.DNI == dni);
        if (adoptant == null)
        {
            return new BadRequestObjectResult($"No existeix adoptant amb DNI {dni}");
        }
        
        return new OkObjectResult(adoptant.Animals);
    }
}