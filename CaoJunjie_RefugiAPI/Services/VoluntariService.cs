using CaoJunjie_API.Data;
using CaoJunjie_API.Model;

namespace CaoJunjie_API.Services;

public class VoluntariService
{
    private readonly RefugiContext db;

    public VoluntariService(RefugiContext db)
    {
        this.db = db;
    }
}