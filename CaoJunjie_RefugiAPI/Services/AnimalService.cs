using CaoJunjie_API.Data;
using CaoJunjie_API.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CaoJunjie_API.Services;

public class AnimalService
{
    private readonly RefugiContext db;

    public AnimalService(RefugiContext db)
    {
        this.db = db;
    }
    
    // ================== Actividad 1 ====================
    
    // Nivel base
    
    // a. GET /api/animals
    public async Task<IActionResult> GetAnimals()
    {
        return new OkObjectResult(await db.Animal.ToListAsync());
    }

    // b. GET /api/animals/{id}
    public async Task<IActionResult> GetAnimal(int id)
    {
        Animal? a = await db.Animal.FindAsync(id);
        if (a == null)
        {
            return new NotFoundObjectResult($"No existeix animal amb id {id}");
        }
        return new OkObjectResult(a);
    }

    // Nivel completa
    
    // c. GET /api/animals/disponibles/{especie}
    public async Task<IActionResult> GetDisponiblesEspecie(string especie)
    {
        if (!Enum.TryParse(especie, true, out Especie e))
        {
            return new BadRequestObjectResult($"L'especie {especie} no existeix");
        }

        List<Animal> disponibles = await db.Animal
            .Where(a => a.Especie == e && !a.EstaAdoptat)
            .OrderBy(a=>a.DataEntrada)
            .ToListAsync();
        return new OkObjectResult(disponibles);
    }

    // d. GET /api/animals/xip/{codi}
    public async Task<IActionResult> GetAnimalPerXip(string codi)
    {
        Animal? a = await db.Animal.FirstOrDefaultAsync(a => a.Xip.Codi == codi);
        if (a == null)
        {
            return new NotFoundObjectResult($"No existeix animal amb xip amb codi {codi}");
        }
        return new OkObjectResult(a);
    }

    // Nivel ampliación
    
    // f. GET /api/animals/cerca?text=
    public async Task<IActionResult> GetAnimalsPerNom(string text)
    {
        if (text.Trim().Length < 2)
        {
            return new NotFoundObjectResult($"El text té menys de 2 caràcters");
        }

        return new OkObjectResult(await db.Animal.Where(a => a.Nom.ToLower().Contains(text.ToLower())).ToListAsync());
    }
}