using RefugiApp.Model;

namespace RefugiApp.Services;

public class VoluntariService
{
    private RefugiContext db;

    public VoluntariService(RefugiContext db)
    {
        this.db = db;
    }

    public void MostrarTot()
    {
        List<Voluntari> llista = db.Voluntari.ToList();
        foreach (Voluntari v in llista)
        {
            Console.WriteLine(v.ToString());
        }
    }
    
    public bool AssignarAnimal(string nomVoluntari, string codiXip)
    {
        Voluntari? voluntari = db.Voluntari.FirstOrDefault(v => v.Nom.Equals(nomVoluntari));
        if (voluntari == null)
        {
            Console.WriteLine($"No existeix voluntari amb nom {nomVoluntari}");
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
            Console.WriteLine($"L'animal amb codi {codiXip} ja esta adoptat");
            return false;
        }

        if (voluntari.Animals.Contains(animal))
        {
            Console.WriteLine($"L'animal amb codi {codiXip} ja esta assignat a voluntari {nomVoluntari}");
            return false;
        }

        if (voluntari.Animals.Count < 4)
        {
            voluntari.Animals.Add(animal);
            db.SaveChanges();
            Console.WriteLine($"S'ha assignat animal amb codi {codiXip} al voluntari {nomVoluntari}");
            return true;
        }
        else
        {
            Console.WriteLine($"Voluntari {nomVoluntari} ja en té 4 animals");
            return false;
        }
    }

    public bool DesassignarAnimal(string nomVoluntari, string codiXip)
    {
        Voluntari? voluntari = db.Voluntari.FirstOrDefault(v => v.Nom.Equals(nomVoluntari));
        if (voluntari == null)
        {
            Console.WriteLine($"No existeix voluntari amb nom {nomVoluntari}");
            return false;
        }

        AnimalService animalService = new AnimalService(db);
        Animal? animal = animalService.CercaPerXip(codiXip);
        if (animal == null)
        {
            return false;
        }

        if (voluntari.Animals.Contains(animal))
        {
            voluntari.Animals.Remove(animal);
            Console.WriteLine($"L'animal amb codi {codiXip} s'ha desassignat al voluntari {nomVoluntari}");
            db.SaveChanges();
            return true;
        }
        else
        {
            Console.WriteLine($"L'animal amb codi {codiXip} no esta assignat al voluntari {nomVoluntari}");
            return false;
        }
    }

    public bool RegistrarPasseig(string nomVoluntari, string codiXip, int minuts)
    {
        Voluntari? voluntari = db.Voluntari.FirstOrDefault(v => v.Nom.Equals(nomVoluntari));
        if (voluntari == null)
        {
            Console.WriteLine($"No existeix voluntari amb nom {nomVoluntari}");
            return false;
        }

        AnimalService animalService = new AnimalService(db);
        Animal? animal = animalService.CercaPerXip(codiXip);
        if (animal == null)
        {
            return false;
        }

        if (animal.Especie != Especie.GOS)
        {
            Console.WriteLine($"L'animal amb codi {codiXip} no es un GOS");
            return false;
        }

        if (minuts <= 0)
        {
            Console.WriteLine($"No es pot passejar minuts negatius o 0");
            return false;
        }

        if (voluntari.Animals.Contains(animal))
        {
            Console.WriteLine($"{nomVoluntari} ha passejat amb {animal.Nom}");
            Console.WriteLine($"Minuts abans de passejar = {voluntari.MinutsPasseig}");
            voluntari.MinutsPasseig += minuts;
            Console.WriteLine($"Minuts despres de passejar = {voluntari.MinutsPasseig}");
            db.SaveChanges();
            return true;
        }
        else
        {
            Console.WriteLine($"L'animal amb codi {codiXip} no esta assignat al voluntari {nomVoluntari}");
            return false;
        }
    }

    public void LlistatVoluntaris(int minAnimals)
    {
        List<Voluntari> voluntaris = db.Voluntari
            .Where(v => v.Animals.Count >= minAnimals)
            .ToList();
        int num = 1;
        foreach (Voluntari v in voluntaris)
        {
            Console.WriteLine($"{num++}. {v.Nom} ({v.Torn}) - animals: {v.Animals.Count} - {v.MinutsPasseig} min");
        }
    }
    
    public List<Voluntari> VoluntarisDeSeniors()
    {
        return db.Voluntari
            .Where(v => v.Animals.Any(a => (DateTime.Today.Year - a.DataNaixement.Year >= 8) && (a.Especie == Especie.GOS)))
            .ToList();
    }

    public void PrintarVoluntaris(List<Voluntari> voluntaris)
    {
        foreach (Voluntari v in voluntaris)
        {
            Console.WriteLine(v.ToString());
        }   
    }

}