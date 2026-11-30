using RefugiApp.Model;

namespace RefugiApp.Services;

public class AnimalService
{
    private RefugiContext db;

    public AnimalService(RefugiContext db)
    {
        this.db = db;
    }

    public List<Animal> GetDisponibles(Especie especie)
    {
        return db.Animal
            .Where(a => a.Especie == especie && a.EstaAdoptat == false)
            .OrderBy(a => a.DataEntrada)
            .ToList();
    }

    public Animal? CercaPerXip(string codiXip)
    {
        if (codiXip.Trim().Length != 15)
        {
            Console.WriteLine("El codi ha de ser exactament 15 caracters");
            return null;
        }
        else
        {
            Animal? animal = db.Animal
                .FirstOrDefault(a => a.Xip.Codi.Equals(codiXip));
            if (animal == null)
            {
                Console.WriteLine($"No hi ha animal amb codi {codiXip}");
                return null;
            }
            else
            {
                return animal;
            }
        }
    }

    public List<Animal> CercaPerNom(string text)
    {
        return db.Animal
            .Where(a => a.Nom.ToLower().Contains(text.ToLower()))
            .ToList();
    }

    public void MostrarVoluntaris(string codiXip)
    {
        Animal? a = CercaPerXip(codiXip);
        if (a != null)
        {
            if (a.Voluntaris.Count != 0)
            {
                Console.WriteLine($"Voluntaris de {a.Nom}: ");
                foreach (Voluntari v in a.Voluntaris)
                {
                    Console.WriteLine(v.ToString());
                }
            }
            else
            {
                Console.WriteLine($"{a.Nom} no té voluntaris");
            }
        }
    }

    public bool CanviarMare(string codiXip, string? codiXipMare)
    {
        Animal? fill = CercaPerXip(codiXip);

        if (fill == null)
        {
            Console.WriteLine($"Animal amb codi {codiXip} no existeix");
            return false;
        }

        if (codiXipMare != null)
        {
            Animal? mare = CercaPerXip(codiXipMare);
            if (mare == null)
            {
                Console.WriteLine($"Animal amb codi {codiXipMare} no existeix");
                return false;
            }

            if (!mare.EsFemella)
            {
                Console.WriteLine($"Animal amb codi {codiXipMare} no es femella");
                return false;
            }

            if (fill.Mare == null)
            {
                Console.WriteLine($"Animal amb codi {codiXipMare} ara es mare de l'animal amb codi {codiXip}");
                fill.Mare = mare;
                db.SaveChanges();
                return true;
            }
            else
            {
                if (fill.Mare.Equals(mare))
                {
                    Console.WriteLine($"Animal amb codi {codiXipMare} ja era mare de l'animal amb codi {codiXip}");
                    return false;
                }
                else
                {
                    Console.WriteLine($"Animal amb codi {codiXipMare} ara es mare de l'animal amb codi {codiXip}");
                    fill.Mare = mare;
                    db.SaveChanges();
                    return true;
                }
            }
        }
        else
        {
            if (fill.Mare != null)
            {
                Console.WriteLine($"Animal amb codi {codiXip} s'ha quedat sense mare :C");
                fill.Mare = null;
                db.SaveChanges();
                return true;
            }
            else
            {
                Console.WriteLine($"Animal amb codi {codiXip} no tenia mare, no s'ha fet canvis");
                return false;
            }
        }
    }

    public bool RegistrarCria(string codiXipMare, Animal cria)
    {
        if (cria.Xip.Codi.Equals(codiXipMare))
        {
            Console.WriteLine($"Els animals tenen que ser diferents");
            return false;
        }

        Animal? mare = CercaPerXip(codiXipMare);
        if (mare == null)
        {
            Console.WriteLine($"Animal amb codi {codiXipMare} no existeix");
            return false;
        }

        if (!mare.EsFemella)
        {
            Console.WriteLine($"Animal amb codi {codiXipMare} no es femella");
            return false;
        }

        if (cria.Mare != null && cria.Mare.Equals(mare))
        {
            Console.WriteLine($"Animal amb codi {codiXipMare} ja te a animal amb codi {cria.Xip.Codi} com cria");
            return false;
        }

        if (CercaPerXip(cria.Xip.Codi) == null)
        {
            Console.WriteLine($"Animal amb codi {cria.Xip.Codi} no existeix a la BD");
            return false;
        }

        if (!cria.Especie.Equals(mare.Especie))
        {
            Console.WriteLine($"Els animals no son de la mateixa especie");
            return false;
        }

        if (cria.DataNaixement < mare.DataNaixement)
        {
            Console.WriteLine($"El fill no pot ser major que la mare");
            return false;
        }

        Console.WriteLine($"Animal amb codi {cria.Xip.Codi} ara es cria de l'animal amb codi {codiXipMare}");
        mare.Cries.Add(cria);
        db.SaveChanges();
        return true;
    }

    public List<Animal> Descendents(string codiXip)
    {
        List<Animal> ret = new List<Animal>();
        BuscarDescendents(CercaPerXip(codiXip), ret);
        return ret;
    }

    public void BuscarDescendents(Animal animal, List<Animal> ret)
    {
        if (animal != null)
        {
            foreach (Animal a in animal.Cries)
            {
                ret.Add(a);
                if (a.Cries.Count != 0)
                {
                    BuscarDescendents(a, ret);
                }
            }
        }
    }

    public void MostrarLlistaAmbNom(List<Animal> animals)
    {
        Console.Write("[");
        foreach (Animal a in animals)
        {
            if (a.Equals(animals[animals.Count - 1]))
            {
                Console.Write($"{a.Nom}]");
            }
            else
            {
                Console.Write($"{a.Nom},");
            }
        }
    }

    public void MostrarMare(Animal a)
    {
        Console.WriteLine($"Mare de {a.Nom}: {(a.Mare != null ? a.Mare.Nom : "sense mare")}");
    }

    public void CalcularDespesaMes()
    {
        Console.WriteLine("");
        List<Animal> animals = db.Animal
            .Where(a => a.EstaAdoptat == false)
            .OrderBy(a => a.Especie)
            .ToList();
        decimal despesaTotal = 0;
        decimal despesaMaxim = 0;
        Animal gordo = null;
        foreach (Animal a in animals)
        {
            decimal despeses = 0;
            if (a.Especie == Especie.GOS)
            {
                despeses = 60;
            }
            else if (a.Especie == Especie.GAT)
            {
                despeses = 40;
            }
            else if (a.Especie == Especie.CONILL)
            {
                despeses = 15;
            }
            else if (a.Especie == Especie.AU)
            {
                despeses = 10;
            }
            else if (a.Especie == Especie.ALTRES)
            {
                despeses = 20;
            }

            string modificadors = "";
            if (a.Voluntaris.Count != 0)
            {
                despeses *= (decimal)0.9;
                modificadors += "Té voluntaris. ";
            }

            if (DateTime.Today.Year - a.DataNaixement.Year >= 8)
            {
                despeses *= (decimal)1.3;
                modificadors += "És sènior. ";
            }

            if (a.Cries.Count != 0)
            {
                int countCria = 0;
                foreach (Animal cria in a.Cries)
                {
                    if (cria.EstaAdoptat == false)
                    {
                        countCria++;
                    }
                }

                if (countCria != 0)
                {
                    despeses *= (decimal)(1 + (countCria * 0.1));
                    modificadors += $"Té {countCria} {(countCria > 1 ? "cries" : "cria")}. ";
                }
            }
            Console.Write($"{a.Nom}[Despesa previa: {a.DespesaAcumulada}$, Despesa del mes: {despeses}$, Despesa actual: ");
            a.DespesaAcumulada += despeses;
            Console.WriteLine($"{a.DespesaAcumulada}$] Modificadors: {(modificadors.Length>0 ? $"{modificadors}" : "no té.")}");
            despesaTotal += despeses;
            if (despeses > despesaMaxim)
            {
                despesaMaxim = despeses;
                gordo = a;
            }
            db.SaveChanges();
        }
        Console.WriteLine();
        Console.WriteLine($"Despesa total mes: {despesaTotal}$. Animal que ha costat més: {gordo.Nom} amb {despesaMaxim}$ de despeses");
    }
    
    public void EstadistiquesPerEspecie()
    {
        var especies = db.Animal
            .GroupBy(a => a.Especie)
            .Select(g => new
            {
                Especie = g.Key,
                Total = g.Count(),
                Adoptats = g.Count(a => a.EstaAdoptat == true),
                Disponibles = g.Count(a => a.EstaAdoptat == false),
                Pes = g.Average(a=>a.Pes)
            })
            .OrderByDescending(x => x.Total)
            .ToList();
        foreach (var v in especies)
        {
            Console.WriteLine($"Especie = {v.Especie}, Total = {v.Total}, Adoptats = {v.Adoptats}" +
                              $", Disponibles = {v.Disponibles}, Pes Mitjà = {v.Pes}");
        }
    }
}