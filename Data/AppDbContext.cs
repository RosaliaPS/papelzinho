
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using AmigoOculto.Models;

namespace AmigoOculto.Data;

public class AppDbContext : IdentityDbContext<IdentityUser>
{
    public AppDbContext(
        DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Grupo> Grupos { get; set; }

    public DbSet<Participante> Participantes { get; set; }

    public DbSet<SugestaoPresente> SugestoesPresentes { get; set; }

    public DbSet<Sorteio> Sorteios { get; set; }

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Grupo>()
            .HasOne<IdentityUser>()
            .WithMany()
            .HasForeignKey(g => g.OrganizadorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Grupo>()
            .HasMany(g => g.Participantes)
            .WithOne()
            .HasForeignKey(p => p.GrupoId);

        modelBuilder.Entity<Participante>()
            .HasMany(p => p.Sugestoes)
            .WithOne()
            .HasForeignKey(s => s.ParticipanteId);

        modelBuilder.Entity<Participante>()
            .HasIndex(p => new { p.GrupoId, p.Email })
            .IsUnique();

        modelBuilder.Entity<Sorteio>()
            .HasOne<Grupo>()
            .WithMany()
            .HasForeignKey(s => s.GrupoId);

        modelBuilder.Entity<Sorteio>()
            .HasOne<Participante>()
            .WithMany()
            .HasForeignKey(s => s.ParticipanteId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Sorteio>()
            .HasOne<Participante>()
            .WithMany()
            .HasForeignKey(s => s.AmigoOcultoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Sorteio>()
            .HasIndex(s => new
            {
                s.GrupoId,
                s.ParticipanteId
            })
            .IsUnique();

        modelBuilder.Entity<Sorteio>()
            .HasIndex(s => new
            {
                s.GrupoId,
                s.AmigoOcultoId
            })
            .IsUnique();
    }
}
