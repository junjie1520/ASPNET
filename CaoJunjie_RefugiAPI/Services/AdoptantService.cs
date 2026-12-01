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
            return new NotFoundObjectResult($"No existeix adoptant amb DNI {dni}");
        }
        
        return new OkObjectResult(adoptant.Animals);
    }
    
    // ================== Actividad 2 ====================
    
    // Nivel completa
    
    // i. PUT /api/adoptants/{dni}/adopta/{codiXip}

    public async Task<IActionResult> Adoptar(string dni, string codiXip)
    {
        Adoptant? adoptant = await db.Adoptant.FirstOrDefaultAsync(a => a.DNI == dni);
        Animal? animal = await db.Animal.FirstOrDefaultAsync(a => a.Xip.Codi == codiXip);

        if (adoptant == null)
        {
            return new ObjectResult($"No existeix adoptant amb DNI {dni}") { StatusCode = 404 };
        }

        if (animal == null)
        {
            return new ObjectResult($"No exiteix animal amb codi xip {codiXip}") { StatusCode = 404 };
        }

        if (animal.EstaAdoptat)
        {
            return new ObjectResult($"L'animal ja esta adoptat") { StatusCode = 409 };
        }

        if (animal.Especie == Especie.GOS && !adoptant.TeJardi)
        {
            return new ObjectResult($"L'animal és un GOS i l'adoptant no té jardi") { StatusCode = 400 };
        }

        if (adoptant.Animals.Count >= 3)
        {
            return new ObjectResult($"L'adoptant ja té 3 animals") { StatusCode = 409 };
        }

        if (adoptant.Animals.Contains(animal))
        {
            return new ObjectResult($"L'adoptant ja ha adaptat a l'animal") { StatusCode = 409 };
        }
        
        adoptant.Animals.Add(animal);
        animal.EstaAdoptat = true;
        animal.DataAdopcio = DateTime.Today;
        animal.Voluntaris.Clear();
        db.SaveChangesAsync();
        return new ObjectResult($"L'adoptant amb DNI {dni} ha adotat l'animal amb codi xip {codiXip} correctament") {StatusCode = 200};
    }
}