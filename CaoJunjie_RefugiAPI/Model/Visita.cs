using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace CaoJunjie_API.Model;

public class Visita
{
    public int VisitaID { get; set; }
    [Required]
    public DateTime Data { get; set; }
    [Required, EnumDataType(typeof(Motiu))]
    public Motiu Motiu { get; set; }
    [Required]
    public int Cost { get; set; }
    [Required, JsonIgnore]
    public virtual Animal Animal { set; get; }

    public Visita()
    {
        
    }

    public override string ToString()
    {
        return $"Visita {{AnimalNom = {Animal.Nom}, Data = {Data}, Motiu = {Motiu}, Cost = {Cost}$}}";
    }
}