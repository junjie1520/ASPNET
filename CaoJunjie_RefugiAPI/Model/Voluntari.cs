using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

namespace CaoJunjie_API.Model;

[Index(nameof(Nom), IsUnique = true)]
public class Voluntari
{
    public int VoluntariID { get; set; }
    [Required, MaxLength(50)] 
    public string Nom { get; set; }
    [Required]
    public Torn Torn { get; set; }
    public int MinutsPasseig { get; set; }
    [JsonIgnore]
    public virtual ICollection<Animal> Animals { get; set; }

    public Voluntari()
    {
        MinutsPasseig = 0;
        Animals = new HashSet<Animal>();
    }

    public override string ToString()
    {
        return $"Voluntari {{VoluntariID = {VoluntariID}, Nom = {Nom}, Torn = {Torn}, MinutsPasseig = {MinutsPasseig}}}";
    }
}