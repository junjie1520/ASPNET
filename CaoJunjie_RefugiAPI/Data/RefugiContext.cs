using CaoJunjie_API.Model;
using Microsoft.EntityFrameworkCore;

namespace CaoJunjie_API.Data;

public class RefugiContext:DbContext
{
    public RefugiContext(
        DbContextOptions<RefugiContext> options)
        : base(options) { }
    public DbSet<Animal> Animal { get; set; }
    public DbSet<Xip> Xip { get; set; }
    public DbSet<Adoptant> Adoptant { get; set; }
    public DbSet<Voluntari> Voluntari { get; set; }
    public DbSet<Visita> Visita { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Animal>()
            .HasOne(x => x.Xip)
            .WithOne(a => a.Animal)
            .HasForeignKey<Animal>("XipID")
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Animal>()
            .Property(a => a.Especie)
            .HasConversion<string>();

        modelBuilder.Entity<Animal>()
            .HasOne(a => a.Adoptant)
            .WithMany(a => a.Animals)
            .HasForeignKey("AdoptantID")
            .IsRequired(false);

        modelBuilder.Entity<Voluntari>()
            .HasMany(v => v.Animals)
            .WithMany(a => a.Voluntaris)
            .UsingEntity(j => j.ToTable("Cura"));

        modelBuilder.Entity<Animal>()
            .HasOne(a => a.Mare)
            .WithMany(a => a.Cries)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Visita>()
            .Property(v => v.Motiu)
            .HasConversion<string>();
        
        modelBuilder.Entity<Animal>()
            .HasMany(a=>a.Visites)
            .WithOne(v=>v.Animal)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Cascade);
    }
}