using CaoJunjie_API.Data;
using CaoJunjie_API.Model;

namespace CaoJunjie_API.Services;

public class VisitaService
{
    // De momento no srive para nada, lo copie y pegue tod o
    private readonly RefugiContext db;
    private Random random = new Random();
    public VisitaService(RefugiContext db)
    {
        this.db = db;
    }
}