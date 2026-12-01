using CaoJunjie_API.Data;
using CaoJunjie_API.DTOs;
using CaoJunjie_API.Model;
using Microsoft.AspNetCore.Http.HttpResults;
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
            return new BadRequestObjectResult($"El text té menys de 2 caràcters");
        }

        return new OkObjectResult(await db.Animal.Where(a => a.Nom.ToLower().Contains(text.ToLower())).ToListAsync());
    }
    
    // ================== Actividad 2 ====================
    
    // Nivel base
    
    // g. POST /api/animals
    // body: AnimalDTO

    public async Task<IActionResult> CrearAnimal(AnimalDTO dto)
    {
        if (!Enum.TryParse(dto.Especie, true, out Especie e))
        {
            return new BadRequestObjectResult($"L'especie {dto.Especie} no existeix");
        }
        
        if (await db.Xip.AnyAsync(x => x.Codi == dto.CodiXip))
        {
            return new ConflictObjectResult($"Codi xip ja existeix");
        }

        Animal a = new Animal
        {
            Nom = dto.Nom,
            Especie = e,
            EsFemella = dto.EsFemella,
            DataNaixement = dto.DataNaixement,
            Pes = dto.Pes,
            Xip = new Xip
            {
                Codi = dto.CodiXip
            }
        };
        db.Animal.Add(a);
        await db.SaveChangesAsync();
        return new ObjectResult(a) { StatusCode = 201 };
    }

    // h. DELETE /api/animals/{id}
    
    public async Task<IActionResult> EliminarAnimal(int id)
    {
        Animal? a = await db.Animal.FindAsync(id);
        if (a == null)
        {
            return new NotFoundObjectResult($"No existeix animal amb id {id}");
        }

        if (a.EstaAdoptat)
        {
            return new ObjectResult($"L'animal esta adoptat") {StatusCode = 409};
        }

        if (a.Cries.Count > 0)
        {
            return new ObjectResult($"L'animal té cries (no lo mates que se quedan sin madre)") { StatusCode = 409 };
        }

        db.Xip.Remove(a.Xip);
        db.Animal.Remove(a);
        await db.SaveChangesAsync();
        return new NoContentResult();
    }
    
    // Nivel ampliación
    
    // j. PUT /api/animals/{id}?nom=…&pes=…

    public async Task<IActionResult> ModificarAnimal(int id, string? nom, double? pes)
    {
        Animal? a = await db.Animal.FindAsync(id);
        if (a == null)
        {
            return new NotFoundObjectResult($"No existeix animal amb id {id}");
        }

        if (nom == null && pes == null)
        {
            return new BadRequestObjectResult($"No hi ha modificació");
        }

        if (nom != null)
        {
            a.Nom = nom;
        }

        if (pes != null)
        {
            if (pes < 0.1 || pes > 100)
            {
                return new BadRequestObjectResult($"Pes fora del rang (0.1, 100)");
            }

            a.Pes = (double) pes;
        }

        db.SaveChangesAsync();
        return new OkObjectResult(a);
    }
}