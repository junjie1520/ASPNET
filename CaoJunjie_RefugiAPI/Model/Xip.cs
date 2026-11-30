using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

namespace CaoJunjie_API.Model;

[Index(nameof(Codi), IsUnique = true)]
public class Xip
{
    public int XipID { get; set; }
    [StringLength(15, MinimumLength = 15)]
    public string Codi { get; set; }
    [Required]
    public DateTime DataImplantacio { get; set; }
    [JsonIgnore]
    public virtual Animal Animal { get; set; }

    public Xip()
    {
        DataImplantacio = DateTime.Today;
    }

    public override string ToString()
    {
        return $"Xip {{XipID = {XipID}, Codi = {Codi}, DataImplantacio = {DataImplantacio}}}";
    }
}