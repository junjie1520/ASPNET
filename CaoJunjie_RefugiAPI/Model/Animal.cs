using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

namespace CaoJunjie_API.Model;

public class Animal
{
    public int AnimalID { get; set; }
    [Required, MaxLength(50)]
    public string Nom { get; set; }
    [Required, EnumDataType(typeof(Especie))]
    public Especie Especie { get; set; }
    [Required]
    public bool EsFemella { get; set; }
    [Required]
    public DateTime DataNaixement { get; set; }
    [Required]
    public DateTime DataEntrada { get; set; }
    [Range(0.1, 100)]
    public double Pes { get; set; }
    public bool EstaAdoptat { get; set; }
    public DateTime? DataAdopcio { get; set; }
    [Precision(8,2)]
    public decimal QuotaAdopcio { get; set; }
    [Required, JsonIgnore]
    public virtual Xip Xip { get; set; }
    [JsonIgnore]
    public virtual Adoptant? Adoptant { get; set; }
    [JsonIgnore]
    public virtual ICollection<Voluntari> Voluntaris { get; set; }
    [JsonIgnore]
    public virtual Animal? Mare { get; set; }
    [JsonIgnore]
    public virtual ICollection<Animal> Cries { get; set; }
    [Precision(8,2)]
    public decimal DespesaAcumulada { get; set; }
    [JsonIgnore]
    public virtual ICollection<Visita> Visites { get; set; }

    public Animal()
    {
        DataEntrada = DateTime.Today;
        EstaAdoptat = false;
        DataAdopcio = null;
        QuotaAdopcio = 0;
        Voluntaris = new HashSet<Voluntari>();
        Cries = new HashSet<Animal>();
        DespesaAcumulada = 0;
        Visites = new HashSet<Visita>();
    }

    public override string ToString()
    {
        return $"Animal {{AnimalID = {AnimalID}, Nom = {Nom}, Especie = {Especie}, Femella = {EsFemella}, " +
               $"DataNaixement = {DataNaixement}, DataEntrada = {DataEntrada}, Pes = {Pes}, " +
               $"Adoptat = {EstaAdoptat}, DataAdopcio = {DataAdopcio}, QuotaAdopcio = {QuotaAdopcio}, XipID = {Xip.XipID}}}";
    }
}