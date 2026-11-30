using RefugiApp.Model;

namespace RefugiApp.Services;

public class VisitaService
{
    private RefugiContext db;
    private Random random = new Random();
    public VisitaService(RefugiContext db)
    {
        this.db = db;
    }

    public void GenerarVisites(int quantes)
    {
        if (quantes > 0)
        {
            Motiu[] motius = Enum.GetValues<Motiu>();
            List<Animal> animals = db.Animal.Where(a => a.EstaAdoptat == false).ToList();
            for (int i = 0; i != quantes; i++)
            {
                Animal a = animals[random.Next(animals.Count)];
                DateTime data = DateTime.Today.AddDays(-random.Next((DateTime.Today - a.DataEntrada).Days));
                Motiu motiu = motius[random.Next(motius.Length)];
                int cost = 0;
                if (motiu == Motiu.CIRURGIA)
                {
                    cost = random.Next(250, 601);
                }else if (motiu == Motiu.FERIDA)
                {
                    cost = random.Next(60, 151);
                }else if (motiu == Motiu.VACUNA)
                {
                    cost = random.Next(25, 51);
                }else if (motiu == Motiu.REVISIO)
                {
                    cost = random.Next(30, 61);
                }
                Visita v = new Visita() { Data = data, Motiu = motiu, Cost = cost, Animal = a};
                db.Visita.Add(v);
                Console.WriteLine(v.ToString());
            }
            db.SaveChanges();
        }
        else
        {
            Console.WriteLine("La quantitat no pot ser 0 o negatiu");
        }
    }

    public void EstadistiquesPerMotiu()
    {
        var motius = db.Visita
            .GroupBy(v => v.Motiu)
            .Select(g => new
            {
                Motiu = g.Key,
                Nombre = g.Count(),
                CostTotal = g.Sum(v => v.Cost),
                CostMitjana = Math.Round(g.Average(v => v.Cost), 2)
            })
            .OrderByDescending(x => x.CostTotal)
            .ToList();
        foreach (var v in motius)
        {
            Console.WriteLine($"Motiu = {v.Motiu}, Nombre de visites = {v.Nombre}, Cost total = {v.CostTotal}$" +
                              $", Cost Mitjà = {v.CostMitjana}$");
        }
    }

    public void EstadistiquesPerMes()
    {
        var mes = db.Visita
            .GroupBy(v => new { v.Data.Year, v.Data.Month })
            .Select(g => new
            {
                Data = g.Key,
                Nombre = g.Count(),
                Total = g.Sum(v => v.Cost)
            })
            .OrderBy(x => x.Data.Year)
            .ThenBy(x=> x.Data.Month)
            .ToList();
        foreach (var m in mes)
        {
            Console.WriteLine($"Visita: Data = {m.Data.Month}/{m.Data.Year}, Cost total = {m.Total}$");
        }
    }
}