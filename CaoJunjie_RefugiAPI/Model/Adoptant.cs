using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

namespace CaoJunjie_API.Model;

[Index(nameof(DNI), IsUnique = true)]
public class Adoptant
{
    public int AdoptantID { get; set; }
    [Required, MaxLength(9)]
    public string DNI { get; set; }
    [Required, MaxLength(50)]
    public string Nom { get; set; }
    [Required, MaxLength(100)]
    public string Cognoms { get; set; }
    [Required]
    public bool TeJardi { get; set; }
    [Required]
    public DateTime DataRegistre { get; set; }
    [JsonIgnore]
    public virtual ICollection<Animal> Animals { get; set; }

    public Adoptant()
    {
        DataRegistre = DateTime.Today;
        Animals = new HashSet<Animal>();
    }

    public override string ToString()
    {
        return $"Adoptant {{AdoptantID = {AdoptantID}, DNI = {DNI}, Nom Complet = {Nom} {Cognoms}, TeJardi = {TeJardi}, DataRegistre = {DataRegistre}}}";
    }
}