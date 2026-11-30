using CaoJunjie_API.Data;
using CaoJunjie_API.Model;

namespace CaoJunjie_API.Services;

public class VisitaService
{
    private readonly RefugiContext db;
    private Random random = new Random();
    public VisitaService(RefugiContext db)
    {
        this.db = db;
    }
}