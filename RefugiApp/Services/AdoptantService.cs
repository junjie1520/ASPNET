using RefugiApp.Model;

namespace RefugiApp.Services;

public class AdoptantService
{
    private RefugiContext db;

    public AdoptantService(RefugiContext db)
    {
        this.db = db;
    }

    public bool Adoptar(string dni, string codiXip)
    {
        Adoptant? adoptant = db.Adoptant
            .FirstOrDefault(a => a.DNI.Equals(dni));
        if (adoptant == null)
        {
            Console.WriteLine($"No existeix adoptant amb dni {dni}");
            return false;
        }
        AnimalService animalService = new AnimalService(db);
        Animal? animal = animalService.CercaPerXip(codiXip);
        if (animal == null)
        {
            return false;
        }

        if (animal.EstaAdoptat)
        {
            Console.WriteLine("L'animal ja esta adoptat");
            return false;
        }

        if (animal.Especie == Especie.GOS && !adoptant.TeJardi)
        {
            Console.WriteLine("L'animal es un GOS i l'adoptant no en té jardi");
            return false;
        }

        if (adoptant.Animals.Count < 3)
        {
            if (animal.Voluntaris.Count != 0)
            {
                animal.Voluntaris.Clear();
            }
            adoptant.Animals.Add(animal);
            animal.Adoptant = adoptant;
            animal.DataAdopcio = DateTime.Today;
            animal.EstaAdoptat = true;
            db.SaveChanges();
            Console.WriteLine($"Adoptant amb dni {dni} ha adoptat l'animal amb codi {codiXip}");
            return true;
        }
        else
        {
            Console.WriteLine("L'adoptant ja en té tres animals");
            return false;
        }
    }

    public bool Retornar(string codiXip)
    {
        AnimalService animalService = new AnimalService(db);
        Animal? animal = animalService.CercaPerXip(codiXip);
        if (animal == null)
        {
            Console.WriteLine($"No existeix animal amb codi {codiXip}");
            return false;
        }
        if (!animal.EstaAdoptat)
        {
            Console.WriteLine($"L'animal amb codi {codiXip} no esta adoptat, no es pot retornar");
            return false;
        }

        Adoptant adoptant = db.Adoptant.FirstOrDefault(a => a.Equals(animal.Adoptant));
        adoptant.Animals.Remove(animal);
        animal.Adoptant = null;
        animal.EstaAdoptat = false;
        animal.DataAdopcio = null;
        animal.DataEntrada = DateTime.Today;
        db.SaveChanges();
        Console.WriteLine($"S'ha retornat l'animal amb codi {codiXip}");
        return true;
    }

    public void LlistatAdoptants(int minAnimals)
    {
        List<Adoptant> adoptants = db.Adoptant
            .Where(a => a.Animals.Count >= minAnimals)
            .OrderByDescending(a => a.Animals.Count)
            .ToList();
        if (adoptants.Count != 0)
        {
            Console.WriteLine("Llista d'adoptants: ");
            foreach (Adoptant adoptant in adoptants)
            {
                Console.WriteLine($"{adoptant.Nom} {adoptant.Cognoms} : {adoptant.Animals.Count} animals");
            }
        }
        else
        {
            Console.WriteLine($"No hi ha adoptants amb {minAnimals} animals o més");
        }
        
    }
}